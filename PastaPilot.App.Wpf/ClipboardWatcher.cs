using System;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using PastaPilot.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PastaPilot.App.Wpf;

public sealed class ClipboardWatcher(MessageWindow window, IClipboardStore store, ILogger<ClipboardWatcher> log) : BackgroundService
{
    const int WM_CLIPBOARDUPDATE = 0x031D;
    [DllImport("user32.dll")] static extern bool AddClipboardFormatListener(IntPtr hwnd);
    [DllImport("user32.dll")] static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var src = (HwndSource)HwndSource.FromHwnd(window.Handle)!;
        src.AddHook(WndProc);
        AddClipboardFormatListener(window.Handle);
        return Task.CompletedTask;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_CLIPBOARDUPDATE)
        {
            try
            {
                System.Windows.Application.Current.Dispatcher.Invoke(async () =>
                {
                    var data = System.Windows.Clipboard.GetDataObject();
                    if (data is null) return;
                    if (data.GetDataPresent(System.Windows.DataFormats.UnicodeText))
                    {
                        var text = (string?)data.GetData(System.Windows.DataFormats.UnicodeText);
                        if (string.IsNullOrWhiteSpace(text)) return;
                        text = Normalize(text);
                        var hash = ComputeSha256(text);
                        var item = new ClipboardItem
                        {
                            Id = ItemId.New(),
                            Kind = ClipboardKind.Text,
                            Utc = DateTime.UtcNow,
                            Text = text,
                            Html = null,
                            Rtf = null,
                            Image = null,
                            Hash = hash,
                            IsFavorite = false,
                            Tags = Array.Empty<string>()
                        };
                        try { await store.AddAsync(item); }
                        catch (DbUpdateException) { /* dedup; ignore */ }
                    }
                });
            }
            catch { /* swallow clipboard races */ }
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
