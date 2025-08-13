using Microsoft.Extensions.Logging;

namespace PastaPilot.App.Wpf;

public sealed class HotkeyService
{
    private readonly MessageWindow _window;
    private readonly TrayService _tray;
    private readonly ILogger<HotkeyService> _log;

    public event EventHandler? OpenPalette;

    public HotkeyService(MessageWindow window, TrayService tray, ILogger<HotkeyService> log)
    {
        _window = window; _tray = tray; _log = log;
        _window.HotkeyPressed += (_, __) => OpenPalette?.Invoke(this, EventArgs.Empty);
        _tray.ShowPalette += (_, __) => OpenPalette?.Invoke(this, EventArgs.Empty);
        _window.Show(); // ensure handle created
    }
}
