using System.Threading.Tasks;
using CreateMatrix;

namespace CreateMatrixTests;

public sealed class ComposeFileTests
{
    [Fact]
    public async Task Create_WritesAllComposeFiles()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await ComposeFile
                .CreateAsync(tempDirectory, TestContext.Current.CancellationToken)
                .ConfigureAwait(true);

            string testFile = Path.Combine(tempDirectory.FullName, "Test.yml");
            string developFile = Path.Combine(tempDirectory.FullName, "Test-develop.yml");
            string latestFile = Path.Combine(tempDirectory.FullName, "Test-latest.yml");

            bool testExists = File.Exists(testFile);
            bool developExists = File.Exists(developFile);
            bool latestExists = File.Exists(latestFile);

            testExists.Should().BeTrue();
            developExists.Should().BeTrue();
            latestExists.Should().BeTrue();
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public async Task Create_UsesLabelForTaggedImages()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await ComposeFile
                .CreateAsync(tempDirectory, TestContext.Current.CancellationToken)
                .ConfigureAwait(true);

            string testFile = Path.Combine(tempDirectory.FullName, "Test.yml");
            string latestFile = Path.Combine(tempDirectory.FullName, "Test-latest.yml");

            string testContents = await File.ReadAllTextAsync(
                    testFile,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);
            string latestContents = await File.ReadAllTextAsync(
                    latestFile,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            testContents.Should().Contain("image: test_nxwitness");
            latestContents.Should().Contain("image: docker.io/ptr727/nxwitness:latest");

            int serviceCount = ProductInfo.GetProductTypes().Count() * 2;
            testContents.Split("stop_grace_period: 120s").Should().HaveCount(serviceCount + 1);
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }
}
