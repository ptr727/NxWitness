using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace CreateMatrixTests;

public sealed class BuildScriptTests
{
    private const string StubDocker = """
        #!/bin/bash
        if [[ "$1 $2" == "buildx build" ]]; then
            echo "$$" >"${STUB_DIR}/build.pid"
            exec sleep 60
        fi
        exit 0
        """;

    [Fact]
    public async Task BuildScript_DiesBySigintAndStopsItsBuild()
    {
        if (!OperatingSystem.IsLinux())
        {
            Assert.Skip("The signal test needs setsid and POSIX signals.");
            return;
        }

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        DirectoryInfo stubDirectory = TestDirectories.CreateTempDirectory();
        Process? loop = null;
        try
        {
            string docker = Path.Combine(stubDirectory.FullName, "docker");
            await File.WriteAllTextAsync(
                docker,
                StubDocker.ReplaceLineEndings("\n") + "\n",
                cancellationToken
            );
            File.SetUnixFileMode(
                docker,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
            );

            ProcessStartInfo startInfo = new("setsid")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            startInfo.ArgumentList.Add("timeout");
            startInfo.ArgumentList.Add("120");
            startInfo.ArgumentList.Add("bash");
            startInfo.ArgumentList.Add("-c");
            startInfo.ArgumentList.Add("bash \"$0\"; echo again");
            startInfo.ArgumentList.Add(FindBuildScript().FullName);
            startInfo.Environment["STUB_DIR"] = stubDirectory.FullName;
            startInfo.Environment["PATH"] =
                stubDirectory.FullName
                + Path.PathSeparator
                + Environment.GetEnvironmentVariable("PATH");

            loop = Process.Start(startInfo);
            loop.Should().NotBeNull();
            Task<string> output = loop.StandardOutput.ReadToEndAsync(cancellationToken);
            Task<string> error = loop.StandardError.ReadToEndAsync(cancellationToken);

            int buildPid = await WaitForPidAsync(
                new FileInfo(Path.Combine(stubDirectory.FullName, "build.pid")),
                cancellationToken
            );

            await RunAsync(
                "kill",
                ["-s", "INT", "--", "-" + loop.Id.ToString(CultureInfo.InvariantCulture)],
                cancellationToken
            );
            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken
            );
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            await loop.WaitForExitAsync(timeout.Token);

            loop.ExitCode.Should().Be(130);
            (await output.ConfigureAwait(true)).Should().NotContain("again");
            (await error.ConfigureAwait(true)).Should().Contain("interrupted by SIGINT");
            Directory
                .Exists("/proc/" + buildPid.ToString(CultureInfo.InvariantCulture))
                .Should()
                .BeFalse();
        }
        finally
        {
            if (loop is not null)
            {
                await KillGroupAsync(loop.Id).ConfigureAwait(true);
            }
            loop?.Dispose();
            TestDirectories.DeleteTempDirectory(stubDirectory);
        }
    }

    private static async Task KillGroupAsync(int groupId)
    {
        ProcessStartInfo startInfo = new("kill")
        {
            UseShellExecute = false,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add("-s");
        startInfo.ArgumentList.Add("KILL");
        startInfo.ArgumentList.Add("--");
        startInfo.ArgumentList.Add("-" + groupId.ToString(CultureInfo.InvariantCulture));
        using Process? process = Process.Start(startInfo);
        if (process is not null)
        {
            _ = await process.StandardError.ReadToEndAsync().ConfigureAwait(false);
            await process.WaitForExitAsync().ConfigureAwait(false);
        }
    }

    private static async Task<int> WaitForPidAsync(
        FileInfo pidFile,
        CancellationToken cancellationToken
    )
    {
        for (int attempt = 0; attempt < 300; attempt++)
        {
            pidFile.Refresh();
            if (pidFile.Exists)
            {
                string text = await File.ReadAllTextAsync(pidFile.FullName, cancellationToken)
                    .ConfigureAwait(false);
                if (int.TryParse(text.Trim(), CultureInfo.InvariantCulture, out int pid))
                {
                    return pid;
                }
            }
            await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken)
                .ConfigureAwait(false);
        }
        throw new TimeoutException("The stub build never started.");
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

    private static FileInfo FindBuildScript()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "NxWitness.slnx")))
            {
                return new FileInfo(Path.Combine(directory.FullName, "Make", "build.sh"));
            }
            directory = directory.Parent;
        }
        throw new FileNotFoundException(
            "The repository root holding NxWitness.slnx was not found."
        );
    }
}
