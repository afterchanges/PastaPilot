using System;
using System.Drawing;
using System.Windows.Forms;

namespace PastaPilot.App.Wpf;

public sealed class TrayService : IDisposable
{
    private NotifyIcon? _icon;

    public void Init()
    {
        _icon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "PastaPilot",
            Visible = true,
            ContextMenuStrip = new ContextMenuStrip()
        };
        _icon.ContextMenuStrip.Items.Add("Open", null, (_, __) => ShowPalette?.Invoke(this, EventArgs.Empty));
        _icon.ContextMenuStrip.Items.Add("Exit", null, (_, __) => Application.Exit());
    }

    public event EventHandler? ShowPalette;

    public void Dispose()
    {
        if (_icon is not null) { _icon.Visible = false; _icon.Dispose(); }
    }
}
