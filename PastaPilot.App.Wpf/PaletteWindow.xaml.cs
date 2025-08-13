using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PastaPilot.Domain;

namespace PastaPilot.App.Wpf;

public partial class PaletteWindow : Window
{
    private readonly IClipboardStore _store;

    public ObservableCollection<(DateTime Utc, string Preview, ClipboardItem Item)> Items { get; } = new();

    public PaletteWindow(IClipboardStore store)
    {
        InitializeComponent();
        _store = store;
        List.ItemsSource = Items;
        Loaded += async (_, __) =>
        {
            await foreach (var it in _store.LatestAsync(50))
                Items.Add((it.Utc.ToLocalTime(), it.Text ?? "[non-text]", (it)));
            SearchBox.KeyUp += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    Items.Clear();
                    await foreach (var it in _store.LatestAsync(50))
                        Items.Add((it.Utc.ToLocalTime(), it.Text ?? "[non-text]", it));
                    return;
                }
                Items.Clear();
                await foreach (var it in _store.SearchAsync(SearchBox.Text, 50))
                    Items.Add((it.Utc.ToLocalTime(), it.Text ?? "[non-text]", it));
            };
            List.MouseDoubleClick += (_, __) => CopySelected();
            List.PreviewKeyDown += (_, e) => { if (e.Key == Key.Enter) { CopySelected(); e.Handled = true; } };
        };
    }

    private void CopySelected()
    {
        if (List.SelectedItem is not ValueTuple<DateTime,string,ClipboardItem> row) return;
        var item = row.Item3;
        if (item.Kind == ClipboardKind.Text && item.Text is not null)
            System.Windows.Clipboard.SetText(item.Text);
        Close();
    }
}
