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
            Text = "Clipboard Pilot",
            Visible = true,
            ContextMenuStrip = new ContextMenuStrip()
        };
        _icon.ContextMenuStrip.Items.Add("Open", null, (_, __) => ShowPalette?.Invoke(this, EventArgs.Empty));
        _icon.ContextMenuStrip.Items.Add("Test Balloon", null, (_, __) => ShowBalloon("Hello from Clipboard Pilot!"));
        _icon.ContextMenuStrip.Items.Add("Exit", null, (_, __) => System.Windows.Application.Current.Shutdown());

        // fire one on startup so you can see it
        ShowBalloon("Clipboard Pilot is running. Press Win+Shift+V.");
    }

    public event EventHandler? ShowPalette;

    public void ShowBalloon(string text)
    {
        if (_icon is null) return;
        _icon.BalloonTipTitle = "Clipboard Pilot";
        _icon.BalloonTipText = text;
        _icon.BalloonTipIcon = ToolTipIcon.Info;
        _icon.ShowBalloonTip(3000); // ~3 seconds
    }

    public void Dispose()
    {
        if (_icon is not null) { _icon.Visible = false; _icon.Dispose(); }
    }
}