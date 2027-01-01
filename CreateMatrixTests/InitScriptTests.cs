using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace CreateMatrixTests;

public sealed class InitScriptTests
{
    private const string Company = "init-script-tests";
    private const string Internal = $"/opt/{Company}/mediaserver";

    // The scripts use fixed system paths, so every command that changes one is a stub
    private const string StubChange = """
        #!/bin/bash
        name="${0##*/}"
        echo "${name} $*" >>"${STUB_DIR}/calls"
        [[ " ${STUB_FAIL} " != *" ${name} "* ]]
        """;

    private const string StubAwk = """
        #!/bin/bash
        PATH="${STUB_PATH}"
        exec awk "${@:1:$#-1}" "${STUB_DIR}/mountinfo"
        """;

    private sealed record ScriptResult(int ExitCode, string Error, string[] Calls);

    [Theory]
    [InlineData("init-nx-permissions", "chown")]
    [InlineData("init-nx-relocate", "chown")]
    [InlineData("init-nx-relocate", "mkdir")]
    [InlineData("init-nx-relocate", "rm")]
    [InlineData("init-nx-relocate", "ln")]
    public async Task InitScript_WarnsAndSucceedsWhenAChangeIsRefused(
        string script,
        string refusedCommand
    )
    {
        ScriptResult result = await RunScriptAsync(script, refusedCommand, "/", Company);

        result.ExitCode.Should().Be(0);
        result.Error.Should().Contain("Warning: failed to");
        result
            .Calls.Should()
            .Contain(call => call.StartsWith(refusedCommand + " ", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("var", "/var")]
    [InlineData("var", "/var/data")]
    [InlineData("etc", "/etc")]
    [InlineData("etc", "/etc/mediaserver.conf")]
    public async Task Relocate_KeepsADirectoryHoldingAMount(string directory, string mount)
    {
        ScriptResult result = await RunScriptAsync(
            "init-nx-relocate",
            "",
            Internal + mount,
            Company
        );

        result.ExitCode.Should().Be(0);
        result.Error.Should().Contain($"{Internal}/{directory} has a volume mounted");
        result.Calls.Should().NotContain($"rm -rf {Internal}/{directory}");
        result
            .Calls.Should()
            .Contain($"chown --verbose {Company}:{Company} --recursive {Internal}/{directory}");
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/config/var")]
    [InlineData(Internal + "/variant")]
    public async Task Relocate_LinksADirectoryHoldingNoMount(string mount)
    {
        ScriptResult result = await RunScriptAsync("init-nx-relocate", "", mount, Company);

        result.ExitCode.Should().Be(0);
        result.Error.Should().NotContain("has a volume mounted");
        result
            .Calls.Should()
            .ContainInOrder(
                $"rm -rf {Internal}/var",
                $"ln -s /config/var {Internal}/var",
                $"rm -rf {Internal}/etc",
                $"ln -s /config/etc {Internal}/etc"
            );
    }

    [Theory]
    [InlineData("init-nx-permissions")]
    [InlineData("init-nx-relocate")]
    public async Task InitScript_StopsBeforeAnyChangeWithoutACompanyName(string script)
    {
        ScriptResult result = await RunScriptAsync(script, "", "/", null);

        result.ExitCode.Should().NotBe(0);
        result.Error.Should().Contain("COMPANY_NAME: unbound variable");
        result.Calls.Should().BeEmpty();
    }

    private static async Task<ScriptResult> RunScriptAsync(
        string script,
        string refusedCommand,
        string mount,
        string? companyName
    )
    {
        if (!OperatingSystem.IsLinux())
        {
            Assert.Skip("The init scripts run on Linux only.");
        }

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        DirectoryInfo stubDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            foreach (string command in (string[])["chown", "mkdir", "rm", "ln"])
            {
                await WriteStubAsync(stubDirectory, command, StubChange, cancellationToken);
            }
            await WriteStubAsync(stubDirectory, "awk", StubAwk, cancellationToken);
            string calls = Path.Combine(stubDirectory.FullName, "calls");
            await File.WriteAllTextAsync(calls, "", cancellationToken);
            await File.WriteAllTextAsync(
                Path.Combine(stubDirectory.FullName, "mountinfo"),
                $"36 35 98:0 / {mount} rw,noatime - ext4 /dev/root rw\n",
                cancellationToken
            );

            string? path = Environment.GetEnvironmentVariable("PATH");
            ProcessStartInfo startInfo = new("bash")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            startInfo.ArgumentList.Add(
                TestDirectories
                    .FindRepositoryFile("Docker", "s6-overlay", "s6-rc.d", script, "run")
                    .FullName
            );
            startInfo.Environment["STUB_DIR"] = stubDirectory.FullName;
            startInfo.Environment["STUB_FAIL"] = refusedCommand;
            startInfo.Environment["STUB_PATH"] = path;
            startInfo.Environment["PATH"] = stubDirectory.FullName + Path.PathSeparator + path;
            _ = startInfo.Environment.Remove("COMPANY_NAME");
            if (companyName is not null)
            {
                startInfo.Environment["COMPANY_NAME"] = companyName;
            }

            using Process? process = Process.Start(startInfo);
            process.Should().NotBeNull();
            Task<string> output = process.StandardOutput.ReadToEndAsync(cancellationToken);
            Task<string> error = process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            _ = await output;
            return new ScriptResult(
                process.ExitCode,
                await error,
                await File.ReadAllLinesAsync(calls, cancellationToken)
            );
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(stubDirectory);
        }
    }

    private static async Task WriteStubAsync(
        DirectoryInfo directory,
        string name,
        string content,
        CancellationToken cancellationToken
    )
    {
        string stub = Path.Combine(directory.FullName, name);
        await File.WriteAllTextAsync(
            stub,
            content.ReplaceLineEndings("\n") + "\n",
            cancellationToken
        );
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(
                stub,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
            );
        }
    }
}
