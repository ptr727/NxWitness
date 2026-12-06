using CreateMatrix;

namespace CreateMatrixTests;

public sealed class CommandLineTests
{
    [Fact]
    public void CreateOptions_UsesDefaultsForMakeCommand()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            FileInfo versionFile = new(Path.Combine(tempDirectory.FullName, "Version.json"));
            File.WriteAllText(versionFile.FullName, "{}");
            DirectoryInfo makeDirectory = new(Path.Combine(tempDirectory.FullName, "Make"));
            DirectoryInfo dockerDirectory = new(Path.Combine(tempDirectory.FullName, "Docker"));
            makeDirectory.Create();
            dockerDirectory.Create();

            CommandLine commandLine = new([
                "make",
                $"--versionpath={versionFile.FullName}",
                $"--makedirectory={makeDirectory.FullName}",
                $"--dockerdirectory={dockerDirectory.FullName}",
            ]);

            CommandLine.Options options = CommandLine.CreateOptions(commandLine.Result);

            options.VersionLabel.Should().Be(VersionInfo.LabelType.Latest);
            options.VersionPath?.FullName.Should().Be(versionFile.FullName);
            options.MakeDirectory?.FullName.Should().Be(makeDirectory.FullName);
            options.DockerDirectory?.FullName.Should().Be(dockerDirectory.FullName);
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public void CreateOptions_ParsesExplicitVersionLabel()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            FileInfo versionFile = new(Path.Combine(tempDirectory.FullName, "Version.json"));
            File.WriteAllText(versionFile.FullName, "{}");
            DirectoryInfo makeDirectory = new(Path.Combine(tempDirectory.FullName, "Make"));
            DirectoryInfo dockerDirectory = new(Path.Combine(tempDirectory.FullName, "Docker"));
            makeDirectory.Create();
            dockerDirectory.Create();

            CommandLine commandLine = new([
                "make",
                $"--versionpath={versionFile.FullName}",
                $"--makedirectory={makeDirectory.FullName}",
                $"--dockerdirectory={dockerDirectory.FullName}",
                "--versionlabel=Beta",
            ]);

            CommandLine.Options options = CommandLine.CreateOptions(commandLine.Result);

            options.VersionLabel.Should().Be(VersionInfo.LabelType.Beta);
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public void CreateOptions_AcceptsMissingVersionPathForVersionCommand()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            FileInfo versionFile = new(Path.Combine(tempDirectory.FullName, "Version.json"));

            CommandLine commandLine = new(["version", $"--versionpath={versionFile.FullName}"]);

            commandLine.Result.Errors.Should().BeEmpty();
            CommandLine.BypassStartup(commandLine.Result).Should().BeFalse();
            CommandLine
                .CreateOptions(commandLine.Result)
                .VersionPath?.FullName.Should()
                .Be(versionFile.FullName);
            versionFile.Exists.Should().BeFalse();
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Theory]
    [InlineData("matrix")]
    [InlineData("make")]
    public void Parse_RejectsMissingVersionPathForReadingCommands(string command)
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            string versionPath = Path.Combine(tempDirectory.FullName, "Version.json");
            List<string> args = [command, $"--versionpath={versionPath}"];
            if (command == "make")
            {
                args.Add($"--makedirectory={tempDirectory.FullName}");
                args.Add($"--dockerdirectory={tempDirectory.FullName}");
            }
            else
            {
                args.Add($"--matrixpath={Path.Combine(tempDirectory.FullName, "Matrix.json")}");
            }

            CommandLine commandLine = new([.. args]);

            commandLine.Result.Errors.Should().ContainSingle();
            CommandLine.BypassStartup(commandLine.Result).Should().BeTrue();
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public void BypassStartup_ReturnsTrueOnHelp()
    {
        CommandLine commandLine = new(["--help"]);

        bool bypass = CommandLine.BypassStartup(commandLine.Result);

        bypass.Should().BeTrue();
    }

    [Fact]
    public void BypassStartup_ReturnsTrueOnParseErrors()
    {
        CommandLine commandLine = new([
            "matrix",
            "--versionpath=missing.json",
            "--matrixpath=matrix.json",
        ]);

        bool bypass = CommandLine.BypassStartup(commandLine.Result);

        bypass.Should().BeTrue();
    }
}
