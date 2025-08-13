using PastaPilot.Domain;

namespace PastaPilot.App.Wpf;

public static class ItemBus
{
    public static event EventHandler<ClipboardItem>? Captured;
    public static void RaiseCaptured(ClipboardItem item) => Captured?.Invoke(null, item);
}
