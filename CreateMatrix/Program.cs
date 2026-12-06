using Serilog.Sinks.SystemConsole.Themes;

// dotnet publish --self-contained false --output ./publish
// ./publish/CreateMatrix matrix --updateversion --matrixpath ./JSON/Matrix.json --versionpath ./JSON/Version.json
// echo $?

namespace CreateMatrix;

internal sealed class Program(
    CommandLine.Options commandLineOptions,
    CancellationToken cancellationToken
)
{
    internal static async Task<int> Main(string[] args)
    {
        Lifetime lifetime = new();
        int exitCode;
        try
        {
            // Parse commandline
            CommandLine commandLine = new(args);

            // Bypass startup for errors or help and version commands
            if (CommandLine.BypassStartup(commandLine.Result))
            {
                exitCode = await commandLine
                    .Result.InvokeAsync(cancellationToken: lifetime.StopToken)
                    .ConfigureAwait(false);
            }
            else
            {
                LoggerConfiguration loggerConfiguration = new LoggerConfiguration()
                    .Enrich.WithThreadId()
                    .WriteTo.Console(
                        theme: AnsiConsoleTheme.Code,
                        formatProvider: CultureInfo.InvariantCulture,
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [t:{ThreadId}{ThreadName}] {Message:lj}{NewLine}{Exception}"
                    );
                Log.Logger = loggerConfiguration.CreateLogger();

                exitCode = await commandLine
                    .Result.InvokeAsync(cancellationToken: lifetime.StopToken)
                    .ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (lifetime.StopRequested)
        {
            Log.Logger.Information("Stopped before the run finished");
            exitCode = Lifetime.ErrorExitCode;
        }
        catch (Exception ex) when (Log.Logger.LogAndHandle(ex))
        {
            exitCode = Lifetime.ErrorExitCode;
        }
        finally
        {
            await Log.CloseAndFlushAsync().ConfigureAwait(false);
        }
        return lifetime.Exit(exitCode);
    }

    internal async Task<int> ExecuteVersionAsync()
    {
        ArgumentNullException.ThrowIfNull(commandLineOptions.VersionPath);

        // Get versions for all products using releases API
        VersionJsonSchema versionSchema = new();
        Log.Logger.Information("Getting version information online...");
        versionSchema.Products.AddRange(ProductInfo.GetProducts());
        foreach (ProductInfo productInfo in versionSchema.Products)
        {
            await productInfo.FetchVersionsAsync(cancellationToken).ConfigureAwait(false);
            productInfo.LogInformation();
            await productInfo.VerifyUrlsAsync(cancellationToken).ConfigureAwait(false);
        }

        // Write to file
        Log.Logger.Information(
            "Writing version information to {Path}",
            commandLineOptions.VersionPath.FullName
        );
        await VersionJsonSchema
            .ToFileAsync(commandLineOptions.VersionPath.FullName, versionSchema, cancellationToken)
            .ConfigureAwait(false);

        return 0;
    }

    internal async Task<int> ExecuteMatrixAsync()
    {
        ArgumentNullException.ThrowIfNull(commandLineOptions.VersionPath);
        ArgumentNullException.ThrowIfNull(commandLineOptions.MatrixPath);

        // Load version info from file
        Log.Logger.Information(
            "Reading version information from {Path}",
            commandLineOptions.VersionPath.FullName
        );
        VersionJsonSchema fileSchema = VersionJsonSchema.FromFile(
            commandLineOptions.VersionPath.FullName
        );

        // Re-verify as rules may have changed after file was written
        foreach (ProductInfo productInfo in fileSchema.Products)
        {
            productInfo.Verify();
            productInfo.LogInformation();
        }

        // Update version information
        if (commandLineOptions.UpdateVersion)
        {
            // Get versions for all products using releases API
            VersionJsonSchema onlineSchema = new();
            Log.Logger.Information("Getting version information online...");
            onlineSchema.Products.AddRange(ProductInfo.GetProducts());
            foreach (ProductInfo productInfo in onlineSchema.Products)
            {
                await productInfo.FetchVersionsAsync(cancellationToken).ConfigureAwait(false);
                productInfo.LogInformation();
            }

            // Make sure the labelled version numbers do not regress
            ReleaseVersionForward.Verify(fileSchema.Products, onlineSchema.Products);

            // Make sure the forward merge did not introduce duplicate version numbers
            onlineSchema.Products.ForEach(productInfo => productInfo.VerifyNoDuplicateVersions());

            // Verify URL's
            foreach (ProductInfo productInfo in onlineSchema.Products)
            {
                await productInfo.VerifyUrlsAsync(cancellationToken).ConfigureAwait(false);
            }

            // Update the file version with the online version
            Log.Logger.Information(
                "Writing version information to {Path}",
                commandLineOptions.VersionPath.FullName
            );
            await VersionJsonSchema
                .ToFileAsync(
                    commandLineOptions.VersionPath.FullName,
                    onlineSchema,
                    cancellationToken
                )
                .ConfigureAwait(false);
            fileSchema = onlineSchema;
        }
        else
        {
            // Verify URL's
            foreach (ProductInfo productInfo in fileSchema.Products)
            {
                await productInfo.VerifyUrlsAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        // Create matrix
        Log.Logger.Information("Creating Matrix from versions");
        MatrixJsonSchema matrixSchema = new();
        matrixSchema.Images.AddRange(ImageInfo.CreateImages(fileSchema.Products));
        Log.Logger.Information("Created {Count} images in matrix", matrixSchema.Images.Count);
        matrixSchema.Images.ForEach(imageInfo => imageInfo.LogInformation());

        // Write matrix
        Log.Logger.Information(
            "Writing matrix information to {Path}",
            commandLineOptions.MatrixPath.FullName
        );
        await MatrixJsonSchema
            .ToFileAsync(commandLineOptions.MatrixPath.FullName, matrixSchema, cancellationToken)
            .ConfigureAwait(false);

        return 0;
    }

    internal async Task<int> ExecuteMakeAsync()
    {
        ArgumentNullException.ThrowIfNull(commandLineOptions.VersionPath);
        ArgumentNullException.ThrowIfNull(commandLineOptions.MakeDirectory);
        ArgumentNullException.ThrowIfNull(commandLineOptions.DockerDirectory);

        // Load version info from file
        Log.Logger.Information(
            "Reading version information from {Path}",
            commandLineOptions.VersionPath.FullName
        );
        VersionJsonSchema versionSchema = VersionJsonSchema.FromFile(
            commandLineOptions.VersionPath.FullName
        );

        // Create Compose files
        await ComposeFile
            .CreateAsync(commandLineOptions.MakeDirectory, cancellationToken)
            .ConfigureAwait(false);

        // Create Docker files
        List<ProductInfo> products = [.. versionSchema.Products];
        await DockerFile
            .CreateAsync(
                products,
                commandLineOptions.DockerDirectory.FullName,
                commandLineOptions.VersionLabel,
                cancellationToken
            )
            .ConfigureAwait(false);

        return 0;
    }
}
