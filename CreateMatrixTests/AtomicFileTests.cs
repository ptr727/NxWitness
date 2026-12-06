using System.Threading;
using System.Threading.Tasks;
using CreateMatrix;

namespace CreateMatrixTests;

public sealed class AtomicFileTests
{
    [Fact]
    public async Task WriteAllTextAsync_ReplacesTheTargetAndLeavesNoTempFile()
    {
        DirectoryInfo directory = TestDirectories.CreateTempDirectory();
        try
        {
            string path = Path.Combine(directory.FullName, "Target.json");
            await File.WriteAllTextAsync(path, "old", TestContext.Current.CancellationToken)
                .ConfigureAwait(true);

            await AtomicFile
                .WriteAllTextAsync(path, "new", TestContext.Current.CancellationToken)
                .ConfigureAwait(true);

            (
                await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)
                    .ConfigureAwait(true)
            )
                .Should()
                .Be("new");
            Directory.GetFileSystemEntries(directory.FullName).Should().Equal(path);
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(directory);
        }
    }

    [Fact]
    public async Task WriteAllTextAsync_WhenCancelled_KeepsTheOldContentAndLeavesNoTempFile()
    {
        DirectoryInfo directory = TestDirectories.CreateTempDirectory();
        try
        {
            string path = Path.Combine(directory.FullName, "Target.json");
            await File.WriteAllTextAsync(path, "old", TestContext.Current.CancellationToken)
                .ConfigureAwait(true);
            using CancellationTokenSource cancelled = new();
            await cancelled.CancelAsync().ConfigureAwait(true);

            Func<Task> write = () => AtomicFile.WriteAllTextAsync(path, "new", cancelled.Token);

            _ = await write.Should().ThrowAsync<OperationCanceledException>().ConfigureAwait(true);
            (
                await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)
                    .ConfigureAwait(true)
            )
                .Should()
                .Be("old");
            Directory.GetFileSystemEntries(directory.FullName).Should().Equal(path);
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(directory);
        }
    }
}
