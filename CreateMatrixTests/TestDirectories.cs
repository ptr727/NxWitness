namespace CreateMatrixTests;

internal static class TestDirectories
{
    public static DirectoryInfo CreateTempDirectory()
    {
        string directoryPath = Path.Combine(
            Path.GetTempPath(),
            "CreateMatrixTests",
            Guid.NewGuid().ToString("N")
        );
        return Directory.CreateDirectory(directoryPath);
    }
}
