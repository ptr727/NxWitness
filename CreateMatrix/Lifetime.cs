using System.Runtime.InteropServices;

namespace CreateMatrix;

[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1001:Types that own disposable fields should be disposable",
    Justification = "A signal handler can still run after its registration is disposed."
)]
internal sealed partial class Lifetime
{
    public const int ErrorExitCode = 1;

    // Exit stores this when it finds no fault or signal, so a later signal keeps its default action.
    private const int ExitDecided = -1;

    private readonly CancellationTokenSource _stop = new();
    private readonly CancellationTokenSource _kill = new();
    private readonly ManualResetEventSlim _cleanupDone = new();
    private readonly ManualResetEventSlim _killDone = new();
    private readonly PosixSignalRegistration[] _registrations;
    private int _stopCount;
    private int _killArmed;
    private int _signalNumber;
    private Exception? _fault;
    private volatile bool _aborting;

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Reliability",
        "CA2000:Dispose objects before losing scope",
        Justification = "The registrations live for the whole run, and Exit disposes them before re-sending a signal."
    )]
    public Lifetime()
    {
        // Callbacks run last-registered first, so this one runs after every tool's kill.
        _ = _kill.Token.Register(_killDone.Set);
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        _registrations =
        [
            PosixSignalRegistration.Create(PosixSignal.SIGINT, OnSignal),
            PosixSignalRegistration.Create(PosixSignal.SIGTERM, OnSignal),
            PosixSignalRegistration.Create(PosixSignal.SIGHUP, OnSignal),
        ];
    }

    public TimeSpan KillBound { get; set; } = TimeSpan.FromSeconds(5);

    public CancellationToken StopToken => _stop.Token;

    public CancellationToken KillToken => _kill.Token;

    public bool StopRequested => _stop.IsCancellationRequested;

    public void Fault(Exception exception)
    {
        _ = Interlocked.CompareExchange(ref _fault, exception, null);
        Log.Error(exception, "Stopping on a fault");
        RequestStop();
    }

    public int Exit(int exitCode)
    {
        // The runtime aborts once the exception handler returns, and a normal exit would hide that.
        if (_aborting)
        {
            Thread.Sleep(Timeout.Infinite);
        }
        _cleanupDone.Set();
        if (Volatile.Read(ref _fault) is not null)
        {
            return ErrorExitCode;
        }
        int number = Interlocked.CompareExchange(ref _signalNumber, ExitDecided, 0);
        if (number == 0)
        {
            return exitCode;
        }
        foreach (PosixSignalRegistration registration in _registrations)
        {
            registration.Dispose();
        }
        if (!OperatingSystem.IsWindows() && Environment.ProcessId != 1)
        {
            _ = SetSignalHandler(number, 0);
            _ = Kill(Environment.ProcessId, number);
        }
        return 128 + number;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "An exception escaping a signal handler ends the process."
    )]
    private void OnSignal(PosixSignalContext context)
    {
        try
        {
            if (
                OperatingSystem.IsWindows()
                && context.Signal is PosixSignal.SIGHUP or PosixSignal.SIGTERM
            )
            {
                _ = Interlocked.CompareExchange(ref _signalNumber, SignalNumber(context.Signal), 0);
                Log.Warning(
                    "{Signal} received, the process ends when this returns",
                    context.Signal
                );
                RequestStop();
                _ = _kill.CancelAsync();
                _ = _cleanupDone.Wait(TimeSpan.FromSeconds(4));
                return;
            }
            if (
                Interlocked.CompareExchange(ref _signalNumber, SignalNumber(context.Signal), 0)
                == ExitDecided
            )
            {
                return;
            }
            int count = Interlocked.Increment(ref _stopCount);
            if (count >= 3)
            {
                Log.Warning("{Signal} received a third time, ending now", context.Signal);
                _kill.Cancel();
                return;
            }
            context.Cancel = true;
            if (count == 2)
            {
                Log.Warning("{Signal} received again, killing tools", context.Signal);
                _ = _kill.CancelAsync();
                return;
            }
            Log.Warning("{Signal} received, stopping", context.Signal);
            RequestStop();
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Signal handler failed: {exception.Message}");
        }
    }

    private void RequestStop()
    {
        if (Interlocked.Exchange(ref _killArmed, 1) == 0)
        {
            _kill.CancelAfter(KillBound);
        }
        _ = _stop.CancelAsync();
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "The process aborts after this handler, so a failure here only loses the kill."
    )]
    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        _aborting = true;
        Console.Error.WriteLine($"Unhandled exception: {e.ExceptionObject}");
        try
        {
            // The stopped run can continue on the cancelling thread, and it waits in Exit for this one.
            Task kill = _kill.CancelAsync();
            if (_killDone.Wait(TimeSpan.FromSeconds(3)))
            {
                _ = kill.Wait(TimeSpan.FromSeconds(3));
            }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Killing the tools failed: {exception.Message}");
        }
        Thread flush = new(Log.CloseAndFlush) { IsBackground = true };
        flush.Start();
        _ = flush.Join(TimeSpan.FromSeconds(3));
    }

    private static void OnUnobservedTaskException(
        object? sender,
        UnobservedTaskExceptionEventArgs e
    ) => Log.Error(e.Exception, "Unobserved task exception");

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Style",
        "IDE0072:Populate switch",
        Justification = "Only these signals are registered, and the discard arm throws on another"
    )]
    private static int SignalNumber(PosixSignal signal) =>
        signal switch
        {
            PosixSignal.SIGHUP => 1,
            PosixSignal.SIGINT => 2,
            PosixSignal.SIGTERM => 15,
            _ => throw new ArgumentOutOfRangeException(nameof(signal), signal, null),
        };

    [LibraryImport("libc", EntryPoint = "signal")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static partial nint SetSignalHandler(int signalNumber, nint handler);

    [LibraryImport("libc", EntryPoint = "kill")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    private static partial int Kill(int processId, int signalNumber);
}
