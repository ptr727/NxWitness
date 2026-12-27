using System.Globalization;
using System.Threading;
using Serilog;

// The runtime runs this class in the app when DOTNET_STARTUP_HOOKS names this assembly.
// It finds the class by this exact name, outside any namespace.
internal static class StartupHook
{
    internal const string ThrowWhenVariable = "CREATEMATRIX_TEST_THROW_WHEN";
    internal const string ReleaseSuffix = ".release";
    internal const string Message = "Thrown by the startup hook";
    internal const string HoldingMarker = "Holding the abort open";

    // Throws once the file exists, on a thread that no catch in the app covers.
    public static void Initialize()
    {
        string? path = Environment.GetEnvironmentVariable(ThrowWhenVariable);
        if (path is null)
        {
            return;
        }
        Thread thread = new(() =>
        {
            while (!File.Exists(path))
            {
                Thread.Sleep(50);
            }

            // Added after the app's own handler, so it runs last and holds the abort open.
            AppDomain.CurrentDomain.UnhandledException += (_, _) => HoldAbort(path + ReleaseSuffix);
            throw new InvalidOperationException(Message);
        })
        {
            IsBackground = true,
        };
        thread.Start();
    }

    // Waits for the test to release it, under a bound so a failed test cannot leave the app running.
    private static void HoldAbort(string releasePath)
    {
        // The app's handler closed its logger, and the test reads the main path's last line.
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
            .CreateLogger();
        Console.Error.WriteLine(HoldingMarker);
        for (int poll = 0; poll < 600 && !File.Exists(releasePath); poll++)
        {
            Thread.Sleep(50);
        }
    }
}
