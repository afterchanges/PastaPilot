using PastaPilot.Domain;

namespace PastaPilot.App.Wpf;

public sealed class HistoryRow
{
    public DateTime Time { get; init; }
    public string Preview { get; init; } = "";
    public ClipboardItem Item { get; init; } = default!;
}
