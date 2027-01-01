using System.Threading;
using System.Threading.Tasks;

namespace CreateMatrixTests;

internal static class TestDirectories
{
    public static DirectoryInfo CreateTempDirectory() =>
        Directory.CreateTempSubdirectory("CreateMatrixTests-");

    public static void DeleteTempDirectory(DirectoryInfo directoryInfo)
    {
        if (!directoryInfo.Exists)
        {
            return;
        }

        directoryInfo.Delete(true);
    }

    public static FileInfo FindRepositoryFile(params string[] relativePath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "NxWitness.slnx")))
            {
                return new FileInfo(Path.Combine([directory.FullName, .. relativePath]));
            }
            directory = directory.Parent;
        }
        throw new FileNotFoundException(
            "The repository root holding NxWitness.slnx was not found."
        );
    }

    public static async Task WriteStubAsync(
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
