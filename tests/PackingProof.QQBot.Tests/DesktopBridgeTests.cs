using System.Windows.Threading;

namespace PackingProof.QQBot.Tests;

[CollectionDefinition("Desktop channel", DisableParallelization = true)]
public sealed class DesktopChannelCollection { }

[Collection("Desktop channel")]
public sealed class DesktopBridgeTests
{
    [Fact]
    public void BackgroundAdapterReportsMissingSetupOpensManagerAndStops()
    {
        const string parent = "PACKINGPROOF_HOST_PID";
        const string channel = "PACKINGPROOF_HOST_CHANNEL";
        string? oldParent = Environment.GetEnvironmentVariable(parent);
        string? oldChannel = Environment.GetEnvironmentVariable(channel);
        string prefix = @"Local\PP-" + Guid.NewGuid().ToString("N");
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            Environment.SetEnvironmentVariable(parent, Environment.ProcessId.ToString());
            Environment.SetEnvironmentVariable(channel, prefix);
            using var stop = new EventWaitHandle(false, EventResetMode.ManualReset, prefix + "-stop");
            using var open = new EventWaitHandle(false, EventResetMode.AutoReset, prefix + "-open");
            using var waiting = new EventWaitHandle(false, EventResetMode.AutoReset, prefix + "-Waiting");
            using var runtime = new QQBotRuntime(new QQBotStateStore(directory.FullName));
            var frame = new DispatcherFrame();
            bool shown = false;
            bool exited = false;
            using var bridge = DesktopBridge.Connect(
                () => { exited = true; frame.Continue = false; },
                () => { shown = true; stop.Set(); }, runtime, Dispatcher.CurrentDispatcher);
            var limit = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            limit.Tick += (_, _) => frame.Continue = false;
            open.Set();
            limit.Start();
            try { Dispatcher.PushFrame(frame); }
            finally { limit.Stop(); }
            Assert.True(waiting.WaitOne(0));
            Assert.True(shown);
            Assert.True(exited);
        }
        finally
        {
            Environment.SetEnvironmentVariable(parent, oldParent);
            Environment.SetEnvironmentVariable(channel, oldChannel);
            directory.Delete(true);
        }
    }
}
