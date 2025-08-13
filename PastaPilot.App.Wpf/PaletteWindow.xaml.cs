using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PastaPilot.Domain;

namespace PastaPilot.App.Wpf;

public partial class PaletteWindow : Window
{
    private readonly IClipboardStore _store;
    public ObservableCollection<HistoryRow> Items { get; } = new();

    public PaletteWindow(IClipboardStore store)
    {
        InitializeComponent();
        _store = store;
        List.ItemsSource = Items;

        Loaded += async (_, __) => await ReloadAsync();
        Activated += async (_, __) => { if (string.IsNullOrWhiteSpace(SearchBox.Text)) await ReloadAsync(); };

        SearchBox.KeyUp += async (_, __) =>
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text)) { await ReloadAsync(); return; }
            await SearchAsync(SearchBox.Text);
        };

        List.MouseDoubleClick += (_, __) => CopySelected();
        List.PreviewKeyDown += (_, e) => { if (e.Key == Key.Enter) { CopySelected(); e.Handled = true; } };

        ItemBus.Captured += async (_, __) => { if (!IsVisible) return; await ReloadAsync(); };
    }

    private async Task ReloadAsync()
    {
        Items.Clear();
        await foreach (var it in _store.LatestAsync(50))
            Items.Add(new HistoryRow { Time = it.Utc.ToLocalTime(), Preview = it.Text ?? "[non-text]", Item = it });
    }

    private async Task SearchAsync(string q)
    {
        Items.Clear();
        await foreach (var it in _store.SearchAsync(q, 50))
            Items.Add(new HistoryRow { Time = it.Utc.ToLocalTime(), Preview = it.Text ?? "[non-text]", Item = it });
    }

    private void CopySelected()
    {
        if (List.SelectedItem is not HistoryRow row) return;
        var it = row.Item;
        if (it.Kind == ClipboardKind.Text && it.Text is not null)
            System.Windows.Clipboard.SetText(it.Text);
        Hide();
    }
}
