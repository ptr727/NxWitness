using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CreateMatrixTests;

public sealed partial class SignalTests
{
    private const string StartMarker = "Getting version information online...";

    private const string RunAndReport = """
        system(@ARGV);
        my $status = $?;
        print "STATUS signal=" . ($status & 127) . " exit=" . ($status >> 8) . "\n";
        """;

    private const string RunApp = """
        echo $$ >"$0"
        ulimit -c 0
        exec env --default-signal=INT,QUIT,HUP "$@"
        """;

    // Fills the app's output pipe through a descriptor of its own, so only the app's writes block.
    private const string FillOutput = """
        use Fcntl;
        sysopen(my $pipe, "/proc/$ARGV[0]/fd/1", O_WRONLY | O_NONBLOCK) or die "open: $!";
        1 while syswrite($pipe, "\n" x 4096);
        exit($!{EAGAIN} ? 0 : 1);
        """;

    [Theory]
    [InlineData("HUP", 1)]
    [InlineData("INT", 2)]
    [InlineData("TERM", 15)]
    public async Task CreateMatrix_DiesBySignalAndLeavesNothingBehind(
        string signalName,
        int signalNumber
    )
    {
        if (!OperatingSystem.IsLinux())
        {
            Assert.Skip("The signal test needs env, perl and POSIX signals.");
            return;
        }

        (string output, string error) = await RunStalledAppAsync(
            (_, _) => { },
            async app =>
            {
                await SignalAsync(signalName, app).ConfigureAwait(true);
                return string.Empty;
            }
        );

        output.Should().Contain($"STATUS signal={signalNumber} exit=0");
        output.Should().Contain("SIG" + signalName + " received");
        error.Should().NotContain("Unhandled exception");
    }

    [Fact]
    public async Task CreateMatrix_HangupWithAnotherSignal_DoesNotEscalate()
    {
        if (!OperatingSystem.IsLinux())
        {
            Assert.Skip("The signal test needs env, perl and POSIX signals.");
            return;
        }

        (string output, string error) = await RunStalledAppAsync(
            (_, _) => { },
            async app =>
            {
                // One shell sends both, so the second lands before the app can finish its stop.
                await RunAsync(
                        "sh",
                        [
                            "-c",
                            "kill -s HUP \"$1\" && kill -s INT \"$1\"",
                            "sh",
                            app.ProcessId.ToString(CultureInfo.InvariantCulture),
                        ],
                        app.CancellationToken
                    )
                    .ConfigureAwait(true);
                return string.Empty;
            }
        );

        // The runtime can run the two handlers in either order, and the first one recorded decides.
        output.Should().MatchRegex("STATUS signal=[12] exit=0");
        output.Should().MatchRegex("SIG(HUP|INT) received, stopping");
        output.Should().NotContain("received again");
        error.Should().NotContain("Signal handler failed");
    }

    [Fact]
    public async Task CreateMatrix_ThirdStopWithStalledOutput_DiesBySignal()
    {
        if (!OperatingSystem.IsLinux())
        {
            Assert.Skip("The signal test needs env, perl and POSIX signals.");
            return;
        }

        (string output, _) = await RunStalledAppAsync(
            (_, _) => { },
            async app =>
            {
                string processId = app.ProcessId.ToString(CultureInfo.InvariantCulture);
                await RunAsync("perl", ["-e", FillOutput, processId], app.CancellationToken)
                    .ConfigureAwait(true);
                for (int stop = 0; stop < 3; stop++)
                {
                    await SignalAsync("INT", app).ConfigureAwait(true);
                    // Two signals sent together can merge into one.
                    await Task.Delay(TimeSpan.FromSeconds(1), app.CancellationToken)
                        .ConfigureAwait(true);
                }

                // Reading the output unblocks the app, so it must be gone before that.
                for (int wait = 0; wait < 50 && Directory.Exists($"/proc/{processId}"); wait++)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(100), app.CancellationToken)
                        .ConfigureAwait(true);
                }
                Directory
                    .Exists($"/proc/{processId}")
                    .Should()
                    .BeFalse("a third stop ends the app even where its output is stalled");
                return string.Empty;
            }
        );

        output.Should().Contain("STATUS signal=2 exit=0");
    }

    [Fact]
    public async Task CreateMatrix_StopDuringAnUnhandledException_DiesByAbort()
    {
        if (!OperatingSystem.IsLinux())
        {
            Assert.Skip("The signal test needs env, perl and POSIX signals.");
            return;
        }

        const string triggerName = "throw";
        (string output, string error) = await RunStalledAppAsync(
            (startInfo, stateDirectory) =>
            {
                startInfo.Environment["DOTNET_STARTUP_HOOKS"] = typeof(StartupHook)
                    .Assembly
                    .Location;
                startInfo.Environment[StartupHook.ThrowWhenVariable] = Path.Combine(
                    stateDirectory.FullName,
                    triggerName
                );
            },
            async app =>
            {
                string triggerPath = Path.Combine(app.StateDirectory.FullName, triggerName);
                await File.WriteAllTextAsync(triggerPath, string.Empty, app.CancellationToken)
                    .ConfigureAwait(true);
                string consumed = await ReadThroughAsync(
                        app.Runner.StandardError,
                        StartupHook.HoldingMarker,
                        app.CancellationToken
                    )
                    .ConfigureAwait(true);
                await SignalAsync("INT", app).ConfigureAwait(true);
                _ = await ReadThroughAsync(
                        app.Runner.StandardOutput,
                        "Stopped before the run finished",
                        app.CancellationToken
                    )
                    .ConfigureAwait(true);
                // The main path exits right after that line, so give a wrong exit time to happen.
                await Task.Delay(TimeSpan.FromSeconds(1), app.CancellationToken)
                    .ConfigureAwait(true);
                await File.WriteAllTextAsync(
                        triggerPath + StartupHook.ReleaseSuffix,
                        string.Empty,
                        app.CancellationToken
                    )
                    .ConfigureAwait(true);
                return consumed;
            }
        );

        // SIGABRT, although the stop ends the main path while the abort is still held open.
        output.Should().Contain("STATUS signal=6 exit=0");
        error.Should().Contain(StartupHook.Message);
    }

    // Stalls the app on a proxy that never answers, then returns what it printed once it ended.
    private static async Task<(string Output, string Error)> RunStalledAppAsync(
        Action<ProcessStartInfo, DirectoryInfo> configure,
        Func<StalledApp, Task<string>> interrupt
    )
    {
        DirectoryInfo workDirectory = TestDirectories.CreateTempDirectory();
        DirectoryInfo stateDirectory = TestDirectories.CreateTempDirectory();
        string pidPath = Path.Combine(stateDirectory.FullName, "app.pid");
        string versionPath = Path.Combine(workDirectory.FullName, "Version.json");

        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        timeout.CancelAfter(TimeSpan.FromSeconds(90));
        CancellationToken cancellationToken = timeout.Token;

        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();
        List<TcpClient> clients = [];
        Task accepting = AcceptAsync(listener, clients, cancellationToken);
        Process? runner = null;
        try
        {
            string proxy = string.Create(
                CultureInfo.InvariantCulture,
                $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}"
            );
            ProcessStartInfo startInfo = new("timeout")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                StandardOutputEncoding = Encoding.UTF8,
            };
            startInfo.ArgumentList.Add("120");
            startInfo.ArgumentList.Add("perl");
            startInfo.ArgumentList.Add("-e");
            startInfo.ArgumentList.Add(RunAndReport);
            startInfo.ArgumentList.Add("sh");
            startInfo.ArgumentList.Add("-c");
            startInfo.ArgumentList.Add(RunApp);
            startInfo.ArgumentList.Add(pidPath);
            startInfo.ArgumentList.Add(
                Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet"
            );
            startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "CreateMatrix.dll"));
            startInfo.ArgumentList.Add("version");
            startInfo.ArgumentList.Add("--versionpath");
            startInfo.ArgumentList.Add(versionPath);
            foreach (
                string name in new[] { "HTTPS_PROXY", "HTTP_PROXY", "https_proxy", "http_proxy" }
            )
            {
                startInfo.Environment[name] = proxy;
            }
            foreach (string name in new[] { "NO_PROXY", "no_proxy", "ALL_PROXY", "all_proxy" })
            {
                _ = startInfo.Environment.Remove(name);
            }

            configure(startInfo, stateDirectory);

            runner = Process.Start(startInfo);
            runner.Should().NotBeNull();
            string output = await ReadThroughAsync(
                    runner.StandardOutput,
                    StartMarker,
                    cancellationToken
                )
                .ConfigureAwait(true);

            int processId = await ReadPidAsync(pidPath, cancellationToken).ConfigureAwait(true);
            string consumed = await interrupt(
                    new StalledApp(runner, processId, stateDirectory, cancellationToken)
                )
                .ConfigureAwait(true);
            Task<string> error = runner.StandardError.ReadToEndAsync(cancellationToken);
            output += await runner
                .StandardOutput.ReadToEndAsync(cancellationToken)
                .ConfigureAwait(true);
            await runner.WaitForExitAsync(cancellationToken).ConfigureAwait(true);

            Directory.GetFileSystemEntries(workDirectory.FullName).Should().BeEmpty();
            return (
                AnsiRegex().Replace(output, string.Empty),
                consumed + await error.ConfigureAwait(true)
            );
        }
        finally
        {
            if (runner is not null)
            {
                if (!runner.HasExited)
                {
                    runner.Kill(true);
                }
                runner.Dispose();
            }
            listener.Stop();
            await accepting.ConfigureAwait(true);
            foreach (TcpClient client in clients)
            {
                client.Dispose();
            }
            TestDirectories.DeleteTempDirectory(workDirectory);
            TestDirectories.DeleteTempDirectory(stateDirectory);
        }
    }

    [GeneratedRegex("\u001b\\[[0-9;]*m")]
    private static partial Regex AnsiRegex();

    private static async Task AcceptAsync(
        TcpListener listener,
        List<TcpClient> clients,
        CancellationToken cancellationToken
    )
    {
        try
        {
            while (true)
            {
                clients.Add(
                    await listener.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false)
                );
            }
        }
        catch (Exception exception)
            when (exception
                    is OperationCanceledException
                        or SocketException
                        or ObjectDisposedException
            )
        {
            return;
        }
    }

    private static async Task<int> ReadPidAsync(string pidPath, CancellationToken cancellationToken)
    {
        string text = await File.ReadAllTextAsync(pidPath, cancellationToken).ConfigureAwait(false);
        return int.Parse(text.Trim(), CultureInfo.InvariantCulture);
    }

    private static async Task<string> ReadThroughAsync(
        StreamReader reader,
        string marker,
        CancellationToken cancellationToken
    )
    {
        StringBuilder text = new();
        while (!text.ToString().Contains(marker, StringComparison.Ordinal))
        {
            string? line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            line.Should().NotBeNull($"the app ended before it printed '{marker}'");
            _ = text.AppendLine(line);
        }
        return text.ToString();
    }

    private static Task SignalAsync(string signalName, StalledApp app) =>
        RunAsync(
            "kill",
            ["-s", signalName, app.ProcessId.ToString(CultureInfo.InvariantCulture)],
            app.CancellationToken
        );

    private static async Task RunAsync(
        string fileName,
        string[] arguments,
        CancellationToken cancellationToken
    )
    {
        ProcessStartInfo startInfo = new(fileName) { UseShellExecute = false };
        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }
        using Process? process = Process.Start(startInfo);
        process.Should().NotBeNull();
        await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        process.ExitCode.Should().Be(0);
    }

    private sealed record StalledApp(
        Process Runner,
        int ProcessId,
        DirectoryInfo StateDirectory,
        CancellationToken CancellationToken
    );
}
