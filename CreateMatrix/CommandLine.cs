using System.Collections.Frozen;
using System.CommandLine;
using System.CommandLine.Parsing;

namespace CreateMatrix;

internal sealed class CommandLine
{
    private static readonly Option<FileInfo> s_newVersionPathOption = CreateVersionPathOption();

    private static readonly Option<FileInfo> s_existingVersionPathOption = CreateVersionPathOption()
        .AcceptExistingOnly();

    private static readonly Option<FileInfo> s_matrixPathOption = new Option<FileInfo>(
        "--matrixpath"
    )
    {
        Description = "Matrix JSON file path.",
    }.AcceptLegalFilePathsOnly();

    private static readonly Option<bool> s_updateVersionOption = new("--updateversion")
    {
        Description = "Update version information from online sources.",
        DefaultValueFactory = _ => false,
    };

    private static readonly Option<DirectoryInfo> s_makeDirectoryOption = new Option<DirectoryInfo>(
        "--makedirectory"
    )
    {
        Description = "Make directory path.",
    }.AcceptExistingOnly();

    private static readonly Option<DirectoryInfo> s_dockerDirectoryOption =
        new Option<DirectoryInfo>("--dockerdirectory")
        {
            Description = "Docker directory path.",
        }.AcceptExistingOnly();

    private static readonly Option<VersionInfo.LabelType> s_versionLabelOption = new(
        "--versionlabel"
    )
    {
        Description = "Version label to apply.",
        DefaultValueFactory = _ => VersionInfo.LabelType.Latest,
    };

    internal CommandLine(string[] args)
    {
        Root = CreateRootCommand();
        Result = Root.Parse(args, new ParserConfiguration { EnablePosixBundling = false });
        Result.InvocationConfiguration.EnableDefaultExceptionHandler = false;
        Result.InvocationConfiguration.ProcessTerminationTimeout = null;
    }

    private static readonly FrozenSet<string> s_cliBypassList = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "--help",
        "--version"
    );

    internal RootCommand Root { get; }
    internal ParseResult Result { get; }

    private static Option<FileInfo> CreateVersionPathOption() =>
        new Option<FileInfo>("--versionpath")
        {
            Description = "Version JSON file path.",
        }.AcceptLegalFilePathsOnly();

    internal static RootCommand CreateRootCommand()
    {
        RootCommand rootCommand = new(
            "CreateMatrix utility to create a matrix of builds from online product versions"
        );
        rootCommand.Subcommands.Add(CreateVersionCommand());
        rootCommand.Subcommands.Add(CreateMatrixCommand());
        rootCommand.Subcommands.Add(CreateMakeCommand());
        return rootCommand;
    }

    private static Command CreateVersionCommand()
    {
        Command versionCommand = new(
            "version",
            "Create version information file from online sources"
        )
        {
            s_newVersionPathOption,
        };
        versionCommand.SetAction(
            (parseResult, cancellationToken) =>
                new Program(CreateOptions(parseResult), cancellationToken).ExecuteVersionAsync()
        );
        return versionCommand;
    }

    private static Command CreateMatrixCommand()
    {
        Command matrixCommand = new("matrix", "Create matrix information file from online sources")
        {
            s_existingVersionPathOption,
            s_matrixPathOption,
            s_updateVersionOption,
        };
        matrixCommand.SetAction(
            (parseResult, cancellationToken) =>
                new Program(CreateOptions(parseResult), cancellationToken).ExecuteMatrixAsync()
        );
        return matrixCommand;
    }

    private static Command CreateMakeCommand()
    {
        Command makeCommand = new("make", "Create Docker and Compose files from version file")
        {
            s_existingVersionPathOption,
            s_makeDirectoryOption,
            s_dockerDirectoryOption,
            s_versionLabelOption,
        };
        makeCommand.SetAction(
            (parseResult, cancellationToken) =>
                new Program(CreateOptions(parseResult), cancellationToken).ExecuteMakeAsync()
        );
        return makeCommand;
    }

    internal static Options CreateOptions(ParseResult parseResult) =>
        new()
        {
            VersionPath = parseResult.GetValue(s_newVersionPathOption)
                ?? parseResult.GetValue(s_existingVersionPathOption),
            MatrixPath = parseResult.GetValue(s_matrixPathOption),
            UpdateVersion = parseResult.GetValue(s_updateVersionOption),
            MakeDirectory = parseResult.GetValue(s_makeDirectoryOption),
            DockerDirectory = parseResult.GetValue(s_dockerDirectoryOption),
            VersionLabel = parseResult.GetValue(s_versionLabelOption),
        };

    internal static bool BypassStartup(ParseResult parseResult) =>
        parseResult.Errors.Count > 0
        || parseResult.CommandResult.Children.Any(symbolResult =>
            symbolResult is OptionResult optionResult
            && s_cliBypassList.Contains(optionResult.Option.Name)
        );

    internal sealed class Options
    {
        internal required FileInfo? VersionPath { get; init; }
        internal required FileInfo? MatrixPath { get; init; }
        internal required bool UpdateVersion { get; init; }
        internal required DirectoryInfo? MakeDirectory { get; init; }
        internal required DirectoryInfo? DockerDirectory { get; init; }
        internal required VersionInfo.LabelType VersionLabel { get; init; }
    }
}
