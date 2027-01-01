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

    [Theory]
    [InlineData("Test.yml")]
    [InlineData("Test-develop.yml")]
    [InlineData("Test-latest.yml")]
    public async Task Create_SetsFullHyphenatedVolumeNames(string fileName)
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await ComposeFile
                .CreateAsync(tempDirectory, TestContext.Current.CancellationToken)
                .ConfigureAwait(true);

            string contents = await File.ReadAllTextAsync(
                    Path.Combine(tempDirectory.FullName, fileName),
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            const string project = "nxwitness-test";
            contents.Should().Contain($"\nname: {project}\n");

            int servicesIndex = contents.IndexOf("\nservices:\n", StringComparison.Ordinal);
            string[] volumeLines =
            [
                .. contents[
                    contents.IndexOf("\nvolumes:\n", StringComparison.Ordinal)..servicesIndex
                ]
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Skip(1)
                    .Where(line => !line.TrimStart().StartsWith('#')),
            ];

            volumeLines.Should().HaveCount(ProductInfo.GetProductTypes().Count() * 10 * 2);
            foreach (string[] volume in volumeLines.Chunk(2))
            {
                string key = volume[0].Trim().TrimEnd(':');
                key.Should().MatchRegex("^[a-z0-9]+(-[a-z0-9]+)*$");
                volume[1].Should().Be($"    name: {project}-{key}");
                contents[servicesIndex..].Should().Contain($"      - {key}:/");
            }
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }
}
