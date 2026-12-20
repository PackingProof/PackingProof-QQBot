using System.Diagnostics;
using System.Windows.Threading;

namespace PackingProof.QQBot;

internal sealed class DesktopBridge : IDisposable
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private readonly EventWaitHandle _stop;
    private readonly EventWaitHandle _open;
    private readonly Process _parent;

    internal static DesktopBridge? Connect(Action exit, Action show, QQBotRuntime runtime, Dispatcher dispatcher)
    {
        string? channel = Environment.GetEnvironmentVariable("PACKINGPROOF_HOST_CHANNEL");
        if (string.IsNullOrEmpty(channel)) return null;
        return new DesktopBridge(channel, exit, show, runtime, dispatcher);
    }

    private DesktopBridge(string channel, Action exit, Action show, QQBotRuntime runtime, Dispatcher dispatcher)
    {
        _stop = EventWaitHandle.OpenExisting(channel + "-stop");
        _open = EventWaitHandle.OpenExisting(channel + "-open");
        _parent = Process.GetProcessById(int.Parse(Environment.GetEnvironmentVariable("PACKINGPROOF_HOST_PID")!));
        _parent.EnableRaisingEvents = true;
        _parent.Exited += (_, _) => dispatcher.BeginInvoke(exit);
        string? last = null;
        _timer.Tick += (_, _) =>
        {
            if (_stop.WaitOne(0)) { exit(); return; }
            if (_open.WaitOne(0)) show();
            string state = runtime.IsRunning ? "Running" : "Waiting";
            if (state == last) return;
            if (EventWaitHandle.TryOpenExisting(channel + "-" + state, out var signal))
            {
                using (signal) signal.Set();
                last = state;
            }
        };
        _timer.Start();
    }

    public void Dispose()
    {
        _timer.Stop();
        _stop.Dispose();
        _open.Dispose();
        _parent.Dispose();
    }
}
