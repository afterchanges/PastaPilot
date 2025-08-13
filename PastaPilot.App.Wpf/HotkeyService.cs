using System.Windows;

namespace PastaPilot.App.Wpf;

public sealed class HotkeyService
{
    private readonly MessageWindow _window;
    private readonly TrayService _tray;
    private readonly PaletteWindow _palette;

    public HotkeyService(MessageWindow window, TrayService tray, PaletteWindow palette)
    {
        _window = window; _tray = tray; _palette = palette;

        _window.HotkeyPressed += (_, __) => TogglePalette();
        _tray.ShowPalette     += (_, __) => TogglePalette();

        _window.Show(); // ensure HWND exists (RegisterHotKey needs it)
    }

    private void TogglePalette()
    {
        if (_palette.IsVisible) { _palette.Hide(); return; }
        _palette.Left = SystemParameters.WorkArea.Left + (SystemParameters.WorkArea.Width - _palette.Width) / 2;
        _palette.Top  = SystemParameters.WorkArea.Top  + (SystemParameters.WorkArea.Height - _palette.Height) / 4;
        _palette.Show();
        _palette.Activate();
    }
}
