using System.Threading;

// The runtime runs this class in the app when DOTNET_STARTUP_HOOKS names this assembly.
// It finds the class by this exact name, outside any namespace.
internal static class StartupHook
{
    internal const string ThrowWhenVariable = "CREATEMATRIX_TEST_THROW_WHEN";
    internal const string Message = "Thrown by the startup hook";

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
            AppDomain.CurrentDomain.UnhandledException += (_, _) =>
                Thread.Sleep(TimeSpan.FromSeconds(5));
            throw new InvalidOperationException(Message);
        })
        {
            IsBackground = true,
        };
        thread.Start();
    }
}
