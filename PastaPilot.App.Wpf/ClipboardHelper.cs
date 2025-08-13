using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;

namespace PastaPilot.App.Wpf;

public static class ClipboardHelper
{
    public static async Task<bool> TrySetTextAsync(string text, int attempts = 5, int delayMs = 50)
    {
        for (int i = 0; i < attempts; i++)
        {
            try { System.Windows.Clipboard.SetText(text); return true; }
            catch (COMException) { /* clipboard busy */ }
            await Task.Delay(delayMs);
        }
        return false;
    }
}
