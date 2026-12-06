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
    private const string OldContent = "{\"SchemaVersion\":0}";

    private const string StartMarker = "Getting version information online...";

    private const string RunAndReport = """
        system(@ARGV);
        my $status = $?;
        print "STATUS signal=" . ($status & 127) . " exit=" . ($status >> 8) . "\n";
        """;

    private const string RunApp = """
        echo $$ >"$0"
        exec env --default-signal=INT,QUIT dotnet "$@"
        """;

    [Theory]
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

        DirectoryInfo workDirectory = TestDirectories.CreateTempDirectory();
        DirectoryInfo stateDirectory = TestDirectories.CreateTempDirectory();
        string pidPath = Path.Combine(stateDirectory.FullName, "app.pid");
        string versionPath = Path.Combine(workDirectory.FullName, "Version.json");
        await File.WriteAllTextAsync(versionPath, OldContent, TestContext.Current.CancellationToken)
            .ConfigureAwait(true);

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

            runner = Process.Start(startInfo);
            runner.Should().NotBeNull();
            Task<string> error = runner.StandardError.ReadToEndAsync(cancellationToken);

            StringBuilder output = new();
            while (!output.ToString().Contains(StartMarker, StringComparison.Ordinal))
            {
                string? line = await runner
                    .StandardOutput.ReadLineAsync(cancellationToken)
                    .ConfigureAwait(true);
                line.Should().NotBeNull("the app ended before it logged its first fetch");
                _ = output.AppendLine(line);
            }

            await RunAsync(
                "kill",
                [
                    "-s",
                    signalName,
                    (await ReadPidAsync(pidPath, cancellationToken).ConfigureAwait(true)).ToString(
                        CultureInfo.InvariantCulture
                    ),
                ],
                cancellationToken
            );
            _ = output.Append(
                await runner.StandardOutput.ReadToEndAsync(cancellationToken).ConfigureAwait(true)
            );
            await runner.WaitForExitAsync(cancellationToken).ConfigureAwait(true);

            string text = AnsiRegex().Replace(output.ToString(), string.Empty);
            text.Should().Contain($"STATUS signal={signalNumber} exit=0");
            text.Should().Contain("SIG" + signalName + " received");
            (await error.ConfigureAwait(true)).Should().NotContain("Unhandled exception");
            Directory.GetFileSystemEntries(workDirectory.FullName).Should().Equal(versionPath);
            (await File.ReadAllTextAsync(versionPath, cancellationToken).ConfigureAwait(true))
                .Should()
                .Be(OldContent);
        }
        finally
        {
            await KillAppAsync(pidPath).ConfigureAwait(true);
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

    private static async Task KillAppAsync(string pidPath)
    {
        if (!File.Exists(pidPath))
        {
            return;
        }
        string text = await File.ReadAllTextAsync(pidPath).ConfigureAwait(false);
        if (int.TryParse(text.Trim(), CultureInfo.InvariantCulture, out int pid))
        {
            ProcessStartInfo startInfo = new("kill")
            {
                UseShellExecute = false,
                RedirectStandardError = true,
            };
            startInfo.ArgumentList.Add("-s");
            startInfo.ArgumentList.Add("KILL");
            startInfo.ArgumentList.Add(pid.ToString(CultureInfo.InvariantCulture));
            using Process? process = Process.Start(startInfo);
            if (process is not null)
            {
                _ = await process.StandardError.ReadToEndAsync().ConfigureAwait(false);
                await process.WaitForExitAsync().ConfigureAwait(false);
            }
        }
    }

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
}
