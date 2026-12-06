namespace CreateMatrix;

internal static class AtomicFile
{
    private static readonly UTF8Encoding s_utf8 = new(false);

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Usage",
        "CA1849:Call async methods when in an async method",
        Justification = "Only the synchronous Flush(true) syncs the content to disk before the rename."
    )]
    internal static async Task WriteAllTextAsync(
        string path,
        string content,
        CancellationToken cancellationToken
    )
    {
        string tempPath = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            FileStream stream = new(
                tempPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                4096,
                FileOptions.Asynchronous
            );
            await using (stream.ConfigureAwait(false))
            {
                await stream
                    .WriteAsync(s_utf8.GetBytes(content), cancellationToken)
                    .ConfigureAwait(false);
                stream.Flush(true);
            }
            File.Move(tempPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }
}
