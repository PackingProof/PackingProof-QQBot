using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace PackingProof.QQBot.Tests;

public sealed class WindowIconTests
{
    [Fact]
    public async Task ManagerAndTrayUseWindowIconsWithoutDependingOnTheProcessExecutable()
    {
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try { VerifyIcons(); finished.SetResult(); }
            catch (Exception error) { finished.SetException(error); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await finished.Task.WaitAsync(TimeSpan.FromSeconds(15), TestContext.Current.CancellationToken);
    }

    private static void VerifyIcons()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var store = new QQBotStateStore(folder.FullName);
            using var runtime = new QQBotRuntime(store);
            var window = new QQBotManagerWindow(store, runtime) { ShowInTaskbar = false };
            try
            {
                Assert.IsAssignableFrom<BitmapFrame>(window.Icon);
                using var tray = new TrayIconService(window, () => { }, () => { });
                IntPtr hwnd = new WindowInteropHelper(window).Handle;
                IntPtr small = SendMessage(hwnd, 0x7F, IntPtr.Zero, IntPtr.Zero);
                IntPtr large = SendMessage(hwnd, 0x7F, new IntPtr(1), IntPtr.Zero);
                Assert.NotEqual(IntPtr.Zero, small);
                Assert.NotEqual(IntPtr.Zero, large);
                IntPtr copy = (IntPtr)typeof(TrayIconService).GetField("_icon",
                    BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(tray)!;
                Assert.NotEqual(small, copy);
                Assert.Equal(Pixels(small), Pixels(copy));
            }
            finally { window.Close(); }
        }
        finally { folder.Delete(true); }
    }

    private static byte[] Pixels(IntPtr icon)
    {
        var bitmap = Imaging.CreateBitmapSourceFromHIcon(icon, System.Windows.Int32Rect.Empty,
            BitmapSizeOptions.FromEmptyOptions());
        int stride = bitmap.PixelWidth * 4;
        byte[] bytes = new byte[stride * bitmap.PixelHeight];
        bitmap.CopyPixels(bytes, stride, 0);
        return bytes;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam);
}
