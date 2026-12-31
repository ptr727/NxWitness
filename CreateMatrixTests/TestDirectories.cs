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
}
