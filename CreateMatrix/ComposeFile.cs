namespace CreateMatrix;

internal static class ComposeFile
{
    private const string ProjectName = "nxwitness-test";

    public static async Task CreateAsync(
        DirectoryInfo makeDirectory,
        CancellationToken cancellationToken
    )
    {
        string makePath = makeDirectory.FullName;

        // Create local Compose file
        string composeFile = CreateComposefile(null);
        string filePath = Path.Combine(makePath, "Test.yml");
        Log.Logger.Information("Writing Compose file to {Path}", filePath);
        await AtomicFile
            .WriteAllTextAsync(
                filePath,
                composeFile.ReplaceLineEndings("\n").TrimEnd('\n') + "\n",
                cancellationToken
            )
            .ConfigureAwait(false);

        // Create develop Compose file
        composeFile = CreateComposefile("develop");
        filePath = Path.Combine(makePath, "Test-develop.yml");
        Log.Logger.Information("Writing Compose file to {Path}", filePath);
        await AtomicFile
            .WriteAllTextAsync(
                filePath,
                composeFile.ReplaceLineEndings("\n").TrimEnd('\n') + "\n",
                cancellationToken
            )
            .ConfigureAwait(false);

        // Create latest Compose file
        composeFile = CreateComposefile("latest");
        filePath = Path.Combine(makePath, "Test-latest.yml");
        Log.Logger.Information("Writing Compose file to {Path}", filePath);
        await AtomicFile
            .WriteAllTextAsync(
                filePath,
                composeFile.ReplaceLineEndings("\n").TrimEnd('\n') + "\n",
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private static string CreateComposefile(string? label)
    {
        // TODO: Switch to volume sub-paths on Moby v26+
        // https://github.com/moby/moby/pull/45687

        // Compose file header
        StringBuilder stringBuilder = new();
        _ = stringBuilder.AppendLineLf(
            $$"""
            # Compose file created by CreateMatrix, do not modify by hand

            name: {{ProjectName}}

            """
        );

        // Create volumes
        _ = stringBuilder.AppendLineLf(CreateVolumes());
        // Create services
        _ = stringBuilder.AppendLineLf(CreateServices(label));

        return stringBuilder.ToString();
    }

    private static string CreateVolumes()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.AppendLineLf(
            """
            volumes:

            """
        );

        // Create a volume for every product
        foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
        {
            // Standard
            _ = stringBuilder.AppendLineLf(CreateVolume(productType, false));

            // LSIO
            _ = stringBuilder.AppendLineLf(CreateVolume(productType, true));
        }

        return stringBuilder.ToString();
    }

    private static string CreateVolume(ProductInfo.ProductType productType, bool lsio)
    {
        string[] volumes = lsio
            ? ["config", "media", "backup", "analytics"]
            : ["etc", "ini", "var", "media", "backup", "analytics"];

        StringBuilder stringBuilder = new();
        _ = stringBuilder.AppendLineLf(
            $"  # Dockerfile : {ProductInfo.GetDocker(productType, lsio)}"
        );
        foreach (string volume in volumes)
        {
            string key = GetVolumeKey(productType, lsio, volume);
            _ = stringBuilder.AppendLineLf($"  {key}:");
            _ = stringBuilder.AppendLineLf($"    name: {ProjectName}-{key}");
        }

        return stringBuilder.ToString();
    }

    private static string GetVolumeKey(
        ProductInfo.ProductType productType,
        bool lsio,
        string volume
    ) => $"{ProductInfo.GetDocker(productType, lsio).ToLowerInvariant()}-{volume}";

    private static string CreateServices(string? label)
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.AppendLineLf(
            """
            services:

            """
        );

        // Create a service for every product
        int standardPort = 7101,
            lsioPort = 7201;
        foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
        {
            // Standard
            _ = stringBuilder.AppendLineLf(
                CreateService(productType, false, standardPort++, label)
            );
            // LSIO
            _ = stringBuilder.AppendLineLf(CreateService(productType, true, lsioPort++, label));
        }

        return stringBuilder.ToString();
    }

    private static string CreateService(
        ProductInfo.ProductType productType,
        bool lsio,
        int port,
        string? label
    )
    {
        string image = string.IsNullOrEmpty(label)
            ? $"test_{ProductInfo.GetDocker(productType, lsio).ToLowerInvariant()}"
            : $"docker.io/ptr727/{ProductInfo.GetDocker(productType, lsio).ToLowerInvariant()}:{label}";
        string service = $$"""
              # Dockerfile : {{ProductInfo.GetDocker(productType, lsio)}}
              # Port : {{port}}
              {{ProductInfo.GetDocker(productType, lsio).ToLowerInvariant()}}:
                image: {{image}}
                container_name: {{ProductInfo.GetDocker(
                productType,
                lsio
            ).ToLowerInvariant()}}-container
                restart: unless-stopped
                stop_grace_period: 120s
                environment:
                  - TZ=America/Los_Angeles
                network_mode: bridge
                ports:
                  - {{port}}:7001

            """;

        if (lsio)
        {
            service += $$"""
                    volumes:
                      - {{GetVolumeKey(productType, lsio, "config")}}:/config
                      - {{GetVolumeKey(productType, lsio, "media")}}:/media
                      - {{GetVolumeKey(productType, lsio, "backup")}}:/backup
                      - {{GetVolumeKey(productType, lsio, "analytics")}}:/analytics

                """;
        }
        else
        {
            service += $$"""
                    volumes:
                      - {{GetVolumeKey(productType, lsio, "etc")}}:/opt/{{ProductInfo.GetCompany(
                    productType
                ).ToLowerInvariant()}}/mediaserver/etc
                      - {{GetVolumeKey(productType, lsio, "ini")}}:/home/{{ProductInfo.GetCompany(
                    productType
                ).ToLowerInvariant()}}/.config/nx_ini
                      - {{GetVolumeKey(productType, lsio, "var")}}:/opt/{{ProductInfo.GetCompany(
                    productType
                ).ToLowerInvariant()}}/mediaserver/var
                      - {{GetVolumeKey(productType, lsio, "media")}}:/media
                      - {{GetVolumeKey(productType, lsio, "backup")}}:/backup
                      - {{GetVolumeKey(productType, lsio, "analytics")}}:/analytics

                """;
        }

        return service;
    }
}
