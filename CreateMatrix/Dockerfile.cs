namespace CreateMatrix;

internal static class DockerFile
{
    private const string UbuntuBaseTag = "noble";
    private const string BaseImage = "docker.io/ptr727/nx-base:ubuntu-" + UbuntuBaseTag;
    private const string BaseImageLsio = "docker.io/ptr727/nx-base-lsio:ubuntu-" + UbuntuBaseTag;

    public static async Task CreateAsync(
        List<ProductInfo> productList,
        string dockerPath,
        VersionInfo.LabelType label,
        CancellationToken cancellationToken
    )
    {
        await CreateBaseDockerfilesAsync(dockerPath, cancellationToken).ConfigureAwait(false);

        // Create a Docker file for each product type
        foreach (ProductInfo.ProductType productType in ProductInfo.GetProductTypes())
        {
            // Find the matching product
            ProductInfo productInfo = productList.Find(item => item.Product == productType)
                ?? throw new InvalidOperationException($"Product not found: {productType}");

            // Get the version for the label, not all releases include Beta and RC labels
            VersionInfo? versionInfo = productInfo.Versions.Find(item =>
                item.Labels.Contains(label)
            );

            // If the specific label is not found, use the latest version
            if (versionInfo == null)
            {
                Log.Logger.Warning(
                    "Label {Label} not found for {Product}, using latest",
                    label,
                    productType
                );
                versionInfo = productInfo.Versions.Find(item =>
                    item.Labels.Contains(VersionInfo.LabelType.Latest)
                );
            }
            if (versionInfo == null)
            {
                throw new InvalidOperationException(
                    $"{productType}: No version found for label {label} or Latest"
                );
            }

            // Create the standard Docker file
            string dockerFile = CreateDockerfile(productType, versionInfo, false);
            string filePath = Path.Combine(
                dockerPath,
                $"{ProductInfo.GetDocker(productType, false)}.Dockerfile"
            );
            await WriteDockerfileAsync(filePath, dockerFile, cancellationToken)
                .ConfigureAwait(false);

            // Create the LSIO Docker file
            dockerFile = CreateDockerfile(productType, versionInfo, true);
            filePath = Path.Combine(
                dockerPath,
                $"{ProductInfo.GetDocker(productType, true)}.Dockerfile"
            );
            await WriteDockerfileAsync(filePath, dockerFile, cancellationToken)
                .ConfigureAwait(false);
        }
    }

    private static async Task WriteDockerfileAsync(
        string filePath,
        string dockerFile,
        CancellationToken cancellationToken
    )
    {
        Log.Logger.Information("Writing Dockerfile to {Path}", filePath);
        await AtomicFile
            .WriteAllTextAsync(
                filePath,
                dockerFile.ReplaceLineEndings("\n").TrimEnd('\n') + "\n",
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private static string CreateDockerfile(
        ProductInfo.ProductType productType,
        VersionInfo versionInfo,
        bool lsio
    )
    {
        // From
        StringBuilder stringBuilder = new();
        _ = stringBuilder.AppendLineLf(CreateFrom(productType, lsio));

        // Args
        _ = stringBuilder.AppendLineLf(CreateArgs(productType, versionInfo, lsio));
        // Install
        _ = stringBuilder.AppendLineLf(CreateInstall(lsio));

        // Entrypoint
        _ = stringBuilder.AppendLineLf(CreateEntrypoint(productType, lsio));

        return stringBuilder.ToString();
    }

    private static string CreateFrom(ProductInfo.ProductType productType, bool lsio)
    {
        string from = $$"""
            # Dockerfile created by CreateMatrix, do not modify by hand
            # Product: {{productType}}
            # Description: {{ProductInfo.GetDescription(productType)}}
            # Company: {{ProductInfo.GetCompany(productType)}}
            # Release: {{ProductInfo.GetRelease(productType)}}
            # LSIO: {{lsio}}

            # https://support.networkoptix.com/hc/en-us/articles/205313168-Nx-Witness-Operating-System-Support
            # Latest Ubuntu supported for v6 is Noble
            # Base images are built in this repo, see Docker/NxBase*.Dockerfile

            """;
        if (lsio)
        {
            from += $$"""
                FROM {{BaseImageLsio}}

                """;
        }
        else
        {
            from += $$"""
                FROM {{BaseImage}}

                """;
        }
        return from;
    }

    private static async Task CreateBaseDockerfilesAsync(
        string dockerPath,
        CancellationToken cancellationToken
    )
    {
        string baseDockerfile = $$"""
            # Base Dockerfile for Nx Witness images
            # Built from ubuntu:{{UbuntuBaseTag}}
            FROM ubuntu:{{UbuntuBaseTag}}

            # Prevent EULA and confirmation prompts in installers
            ARG DEBIAN_FRONTEND=noninteractive

            # Common packages used by all product images
            # https://github.com/ptr727/NxWitness/issues/282
            RUN apt-get update \
                && apt-get upgrade --yes \
                && apt-get install --no-install-recommends --yes \
                    ca-certificates \
                    gdb \
                    libasound2t64 \
                    libdrm2 \
                    libgomp1 \
                    sudo \
                    unzip \
                    wget \
                && apt-get clean \
                && apt-get autoremove --purge --yes \
                && rm -rf /var/lib/apt/lists/*
            """;

        string baseFilePath = Path.Combine(dockerPath, "NxBase.Dockerfile");
        await WriteDockerfileAsync(baseFilePath, baseDockerfile, cancellationToken)
            .ConfigureAwait(false);

        string baseLsioDockerfile = $$"""
            # Base Dockerfile for Nx Witness LSIO images
            # Built from lsiobase/ubuntu:{{UbuntuBaseTag}}
            FROM lsiobase/ubuntu:{{UbuntuBaseTag}}

            # Prevent EULA and confirmation prompts in installers
            ARG DEBIAN_FRONTEND=noninteractive

            # Common packages used by all product images
            # https://github.com/ptr727/NxWitness/issues/282
            RUN apt-get update \
                && apt-get upgrade --yes \
                && apt-get install --no-install-recommends --yes \
                    ca-certificates \
                    gdb \
                    libasound2t64 \
                    libdrm2 \
                    libgomp1 \
                    unzip \
                    wget \
                && apt-get clean \
                && apt-get autoremove --purge --yes \
                && rm -rf /var/lib/apt/lists/*
            """;

        string baseLsioFilePath = Path.Combine(dockerPath, "NxBase-LSIO.Dockerfile");
        await WriteDockerfileAsync(baseLsioFilePath, baseLsioDockerfile, cancellationToken)
            .ConfigureAwait(false);
    }

    private static string CreateArgs(
        ProductInfo.ProductType productType,
        VersionInfo versionInfo,
        bool lsio
    ) => $$"""
        # Labels
        ARG LABEL_NAME="{{ProductInfo.GetDocker(productType, lsio)}}"
        ARG LABEL_DESCRIPTION="{{ProductInfo.GetDescription(productType)}}"
        ARG LABEL_VERSION="{{versionInfo.Version}}"

        # Download URL and version
        # Current values are defined by the build pipeline
        ARG DOWNLOAD_X64_URL="{{versionInfo.UriX64}}"
        ARG DOWNLOAD_ARM64_URL="{{versionInfo.UriArm64}}"
        ARG DOWNLOAD_VERSION="{{versionInfo.Version}}"

        # Used for ${COMPANY_NAME} setting the server user and install directory
        ARG RUNTIME_NAME="{{ProductInfo.GetCompany(productType)}}"

        # Global builder variables
        # https://docs.docker.com/engine/reference/builder/#automatic-platform-args-in-the-global-scope
        ARG \
            # Platform of the build result. Eg linux/amd64, linux/arm/v7, windows/amd64
            TARGETPLATFORM \
            # Architecture component of TARGETPLATFORM
            TARGETARCH \
            # Platform of the node performing the build
            BUILDPLATFORM

        # Prevent EULA and confirmation prompts in installers
        ARG DEBIAN_FRONTEND=noninteractive

        # Media server user and directory name
        ENV COMPANY_NAME=${RUNTIME_NAME}

        # Labels
        LABEL name=${LABEL_NAME}-${DOWNLOAD_VERSION} \
            description=${LABEL_DESCRIPTION} \
            version=${LABEL_VERSION} \
            maintainer="Pieter Viljoen <ptr727@users.noreply.github.com>"

        """;

    private static string CreateInstall(bool lsio)
    {
        // Install
        string install = """
            # Download the installer file
            WORKDIR /temp
            COPY download.sh /temp/download.sh
            RUN /bin/bash /temp/download.sh "${DOWNLOAD_X64_URL}" "${DOWNLOAD_ARM64_URL}" "${TARGETPLATFORM:-}"


            """;
        if (lsio)
        {
            install += """
                # Rename the LSIO "abc" user and group to ${COMPANY_NAME}
                COPY lsio-rename-user.sh /temp/lsio-rename-user.sh
                RUN /bin/bash /temp/lsio-rename-user.sh "${COMPANY_NAME}"


                """;
        }

        install += """
            # Install the mediaserver
            RUN apt-get update \
                && apt-get install --no-install-recommends --yes \
                    ./vms_server.deb \
                # Cleanup
                && apt-get clean \
                && apt-get autoremove --purge --yes \
                && rm -rf /var/lib/apt/lists/* \
                && rm -rf /temp

            WORKDIR /


            """;
        if (lsio)
        {
            install += """
                # Set ownership permissions
                RUN chown --verbose ${COMPANY_NAME}:${COMPANY_NAME} /opt/${COMPANY_NAME}/mediaserver/bin \
                    && chown --verbose ${COMPANY_NAME}:${COMPANY_NAME} /opt/${COMPANY_NAME}/mediaserver/bin/external.dat

                """;
        }
        else
        {
            install += """
                # Add the mediaserver ${COMPANY_NAME} user to the sudoers group
                # Only allow sudo no password access to the root-tool and to one exact chown
                RUN echo "${COMPANY_NAME} ALL = NOPASSWD: /opt/${COMPANY_NAME}/mediaserver/bin/root-tool" > /etc/sudoers.d/${COMPANY_NAME}
                # Keep the open-file limit set by entrypoint.sh, sudo resets it to 1024 otherwise
                RUN echo "Defaults!/opt/${COMPANY_NAME}/mediaserver/bin/root-tool rlimit_nofile=user" >> /etc/sudoers.d/${COMPANY_NAME}
                # Used by entrypoint.sh, which must run exactly this command
                RUN echo "${COMPANY_NAME} ALL = NOPASSWD: /usr/bin/chown --recursive ${COMPANY_NAME}\:${COMPANY_NAME} /opt/${COMPANY_NAME}/mediaserver/etc" >> /etc/sudoers.d/${COMPANY_NAME}
                # The mode sudo recommends, visudo --check rejects the default 0644
                RUN chmod 0440 /etc/sudoers.d/${COMPANY_NAME}

                """;
        }

        return install;
    }

    private static string CreateEntrypoint(ProductInfo.ProductType productType, bool lsio) =>
        // Entrypoint
        lsio
            ? """
                # Copy etc init and services files
                # https://www.linuxserver.io/blog/how-is-container-formed
                COPY s6-overlay /etc/s6-overlay

                # The default .ini location is below /root, which the mediaserver user cannot access
                ENV NX_INI_DIR=/config/ini

                # Expose port 7001
                EXPOSE 7001

                # Create mount points
                # Config links will be created at runtime, see Docker/s6-overlay/s6-rc.d/init-nx-relocate/run
                # /opt/${COMPANY_NAME}/mediaserver/etc -> /config/etc
                # /opt/${COMPANY_NAME}/mediaserver/var -> /config/var
                # /config/ini is used directly, see NX_INI_DIR
                # /config is for configuration
                # /media is for recordings
                # /backup is for backups
                # /analytics is for analytics
                VOLUME /config /media /backup /analytics
                """
            : $$"""
                # Copy the entrypoint.sh launch script
                # entrypoint.sh will run the mediaserver and root-tool
                COPY entrypoint.sh /opt/entrypoint.sh
                RUN chmod +x /opt/entrypoint.sh

                # Run the entrypoint as the mediaserver ${COMPANY_NAME} user
                # Note that this user exists in the container and does not directly map to a user on the host
                USER ${COMPANY_NAME}

                # Runs entrypoint.sh on container start
                ENTRYPOINT ["/opt/entrypoint.sh"]

                # Expose port 7001
                EXPOSE 7001

                # Create mount points
                # Link config directly to internal paths
                # /mnt/config/etc:opt/{{ProductInfo.GetCompany(
                    productType
                ).ToLowerInvariant()}}/mediaserver/etc
                # /mnt/config/nx_ini:/home/{{ProductInfo.GetCompany(
                    productType
                ).ToLowerInvariant()}}/.config/nx_ini
                # /mnt/config/var:/opt/{{ProductInfo.GetCompany(
                    productType
                ).ToLowerInvariant()}}/mediaserver/var
                # /media is for recordings
                # /backup is for backups
                # /analytics is for analytics
                VOLUME /media /backup /analytics
                """;
}
