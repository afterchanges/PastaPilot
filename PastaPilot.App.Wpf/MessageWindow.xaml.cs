using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace PastaPilot.App.Wpf;

public partial class MessageWindow : Window
{
    public IntPtr Handle { get; private set; }
    public event EventHandler? HotkeyPressed;

    const int WM_HOTKEY = 0x0312;
    const uint MOD_SHIFT = 0x0004;
    const uint MOD_ALT   = 0x0001;
    const uint MOD_WIN   = 0x0008;
    const int VK_V = 0x56;

    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public MessageWindow()
    {
        InitializeComponent();
        SourceInitialized += OnSourceInitialized;
        Loaded += (_, __) => Hide();
        Closed += (_, __) => { if (Handle != IntPtr.Zero) UnregisterHotKey(Handle, 1); };
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        var source = (HwndSource)PresentationSource.FromVisual(this)!;
        Handle = source.Handle;
        source.AddHook(WndProc);

        // Try Win+Shift+V, else Win+Alt+V
        if (!RegisterHotKey(Handle, 1, MOD_WIN | MOD_SHIFT, (uint)VK_V))
        {
            RegisterHotKey(Handle, 1, MOD_WIN | MOD_ALT, (uint)VK_V);
            // Optional: toast via tray so you know we fell back
            (System.Windows.Application.Current as App)?.Notify("Hotkey changed to Win+Alt+V (Win+Shift+V was busy).");
        }
    }


    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY) { HotkeyPressed?.Invoke(this, EventArgs.Empty); handled = true; }
        return IntPtr.Zero;
    }
}
