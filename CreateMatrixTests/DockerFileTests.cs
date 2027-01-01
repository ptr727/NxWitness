using System.Threading.Tasks;
using CreateMatrix;

namespace CreateMatrixTests;

public sealed class DockerFileTests
{
    [Fact]
    public async Task Create_WritesDockerfilesForAllProducts()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            List<ProductInfo> products = CreateProducts();

            await DockerFile
                .CreateAsync(
                    products,
                    tempDirectory.FullName,
                    VersionInfo.LabelType.Latest,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
            {
                string standardFile = Path.Combine(
                    tempDirectory.FullName,
                    $"{ProductInfo.GetDocker(productType, false)}.Dockerfile"
                );
                string lsioFile = Path.Combine(
                    tempDirectory.FullName,
                    $"{ProductInfo.GetDocker(productType, true)}.Dockerfile"
                );

                bool standardExists = File.Exists(standardFile);
                bool lsioExists = File.Exists(lsioFile);
                standardExists.Should().BeTrue();
                lsioExists.Should().BeTrue();
            }
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public async Task Create_UsesLatestWhenLabelMissing()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            List<ProductInfo> products = CreateProducts();

            await DockerFile
                .CreateAsync(
                    products,
                    tempDirectory.FullName,
                    VersionInfo.LabelType.Beta,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            string nxGoFile = Path.Combine(
                tempDirectory.FullName,
                $"{ProductInfo.GetDocker(ProductInfo.ProductType.NxGo, false)}.Dockerfile"
            );
            string nxMetaFile = Path.Combine(
                tempDirectory.FullName,
                $"{ProductInfo.GetDocker(ProductInfo.ProductType.NxMeta, false)}.Dockerfile"
            );

            string nxGoContents = await File.ReadAllTextAsync(
                    nxGoFile,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);
            string nxMetaContents = await File.ReadAllTextAsync(
                    nxMetaFile,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            nxGoContents.Should().Contain("ARG LABEL_VERSION=\"5.1.0.12345\"");
            nxMetaContents.Should().Contain("ARG LABEL_VERSION=\"5.2.0.23456\"");
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public async Task Create_SetsIniDirectoryForLsioOnly()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await DockerFile
                .CreateAsync(
                    CreateProducts(),
                    tempDirectory.FullName,
                    VersionInfo.LabelType.Latest,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
            {
                string standardContents = await File.ReadAllTextAsync(
                        Path.Combine(
                            tempDirectory.FullName,
                            $"{ProductInfo.GetDocker(productType, false)}.Dockerfile"
                        ),
                        TestContext.Current.CancellationToken
                    )
                    .ConfigureAwait(true);
                string lsioContents = await File.ReadAllTextAsync(
                        Path.Combine(
                            tempDirectory.FullName,
                            $"{ProductInfo.GetDocker(productType, true)}.Dockerfile"
                        ),
                        TestContext.Current.CancellationToken
                    )
                    .ConfigureAwait(true);

                standardContents.Should().NotContain("NX_INI_DIR");
                lsioContents.Should().Contain("ENV NX_INI_DIR=/config/ini\n");
            }
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Fact]
    public async Task Create_KeepsOpenFileLimitThroughSudoForStandardOnly()
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await DockerFile
                .CreateAsync(
                    CreateProducts(),
                    tempDirectory.FullName,
                    VersionInfo.LabelType.Latest,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
            {
                string standardContents = await File.ReadAllTextAsync(
                        Path.Combine(
                            tempDirectory.FullName,
                            $"{ProductInfo.GetDocker(productType, false)}.Dockerfile"
                        ),
                        TestContext.Current.CancellationToken
                    )
                    .ConfigureAwait(true);
                string lsioContents = await File.ReadAllTextAsync(
                        Path.Combine(
                            tempDirectory.FullName,
                            $"{ProductInfo.GetDocker(productType, true)}.Dockerfile"
                        ),
                        TestContext.Current.CancellationToken
                    )
                    .ConfigureAwait(true);

                standardContents
                    .Should()
                    .Contain("mediaserver/bin/root-tool rlimit_nofile=user\" >> /etc/sudoers.d/");
                standardContents
                    .Should()
                    .Contain(
                        "NOPASSWD: /usr/bin/chown --recursive ${COMPANY_NAME}\\:${COMPANY_NAME} /opt/${COMPANY_NAME}/mediaserver/etc\" >> /etc/sudoers.d/"
                    );
                standardContents
                    .IndexOf(
                        "RUN chmod 0440 /etc/sudoers.d/${COMPANY_NAME}",
                        StringComparison.Ordinal
                    )
                    .Should()
                    .BeGreaterThan(
                        standardContents.LastIndexOf("> /etc/sudoers.d/", StringComparison.Ordinal)
                    );
                lsioContents.Should().NotContain("rlimit_nofile").And.NotContain("sudoers");
            }
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_LeavesRootAsWorkingDirectory(bool lsio)
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await DockerFile
                .CreateAsync(
                    CreateProducts(),
                    tempDirectory.FullName,
                    VersionInfo.LabelType.Latest,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
            {
                string[] lines = await File.ReadAllLinesAsync(
                        Path.Combine(
                            tempDirectory.FullName,
                            $"{ProductInfo.GetDocker(productType, lsio)}.Dockerfile"
                        ),
                        TestContext.Current.CancellationToken
                    )
                    .ConfigureAwait(true);

                lines
                    .Last(line => line.StartsWith("WORKDIR ", StringComparison.Ordinal))
                    .Should()
                    .Be("WORKDIR /");
            }
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    [Theory]
    [InlineData("NxBase.Dockerfile")]
    [InlineData("NxBase-LSIO.Dockerfile")]
    public async Task Create_InstallsPluginLibrariesInBaseImages(string fileName)
    {
        DirectoryInfo tempDirectory = TestDirectories.CreateTempDirectory();
        try
        {
            await DockerFile
                .CreateAsync(
                    CreateProducts(),
                    tempDirectory.FullName,
                    VersionInfo.LabelType.Latest,
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            string contents = await File.ReadAllTextAsync(
                    Path.Combine(tempDirectory.FullName, fileName),
                    TestContext.Current.CancellationToken
                )
                .ConfigureAwait(true);

            contents.Should().Contain(" libasound2t64 ").And.Contain(" libgomp1 ");
        }
        finally
        {
            TestDirectories.DeleteTempDirectory(tempDirectory);
        }
    }

    private static List<ProductInfo> CreateProducts()
    {
        List<ProductInfo> products = [];
        foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
        {
            ProductInfo productInfo = new() { Product = productType };

            VersionInfo latest = new()
            {
                Version = "5.1.0.12345",
                UriX64 = "https://example.com/x64.deb",
                UriArm64 = "https://example.com/arm64.deb",
            };
            latest.Labels.Add(VersionInfo.LabelType.Latest);
            latest.Labels.Add(VersionInfo.LabelType.Stable);
            productInfo.Versions.Add(latest);

            if (productType == ProductInfo.ProductType.NxMeta)
            {
                VersionInfo beta = new()
                {
                    Version = "5.2.0.23456",
                    UriX64 = "https://example.com/x64-beta.deb",
                    UriArm64 = "https://example.com/arm64-beta.deb",
                };
                beta.Labels.Add(VersionInfo.LabelType.Beta);
                productInfo.Versions.Add(beta);
            }

            products.Add(productInfo);
        }

        return products;
    }
}
