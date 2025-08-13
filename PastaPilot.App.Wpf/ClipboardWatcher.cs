using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using PastaPilot.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace PastaPilot.App.Wpf;

public sealed class ClipboardWatcher(MessageWindow window, IClipboardStore store) : BackgroundService
{
    const int WM_CLIPBOARDUPDATE = 0x031D;
    [DllImport("user32.dll")] static extern bool AddClipboardFormatListener(IntPtr hwnd);
    [DllImport("user32.dll")] static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        void Attach()
        {
            var src = (HwndSource)HwndSource.FromHwnd(window.Handle)!;
            src.AddHook(WndProc);
            AddClipboardFormatListener(window.Handle);
        }
        System.Windows.Application.Current!.Dispatcher.Invoke(() =>
        {
            if (window.Handle != IntPtr.Zero) Attach();
            else window.SourceInitialized += (_, __) => Attach();
        });
        return Task.CompletedTask;
    }

    private static async Task<string?> ReadTextWithRetryAsync(int attempts = 4)
    {
        for (int i = 0; i < attempts; i++)
        {
            try
            {
                if (System.Windows.Clipboard.ContainsText())
                    return System.Windows.Clipboard.GetText(System.Windows.TextDataFormat.UnicodeText);
            }
            catch (COMException) { /* clipboard busy */ }
            await Task.Delay(50);
        }
        return null;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_CLIPBOARDUPDATE)
        {
            _ = System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                var text = await ReadTextWithRetryAsync();
                if (string.IsNullOrWhiteSpace(text)) return;

                text = Normalize(text);
                var hash = ComputeSha256(text);
                var item = new ClipboardItem(ItemId.New(), ClipboardKind.Text, DateTime.UtcNow,
                                             text, null, null, null, hash, false, Array.Empty<string>());
                try { await store.AddAsync(item); ItemBus.RaiseCaptured(item); }
                catch (DbUpdateException) { /* duplicate, ignore */ }
            });
            handled = true;
        }
        return IntPtr.Zero;
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        RemoveClipboardFormatListener(window.Handle);
        return base.StopAsync(cancellationToken);
    }

    private static string Normalize(string s) =>
        s.Replace("\r\n", "\n").Replace("\r", "\n").Trim();

    private static string ComputeSha256(string s)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(s);
        return Convert.ToHexString(sha.ComputeHash(bytes));
    }
}
