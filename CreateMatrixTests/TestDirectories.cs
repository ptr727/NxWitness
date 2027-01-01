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
}
