using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PastaPilot.Domain;

namespace PastaPilot.App.Wpf;

public partial class PaletteWindow : Window
{
    private readonly IClipboardStore _store;
    public ObservableCollection<HistoryRow> Items { get; } = new();

    public ICommand CopyCommand { get; }
    public ICommand CopyPlainCommand { get; }

    public PaletteWindow(IClipboardStore store)
    {
        InitializeComponent();
        _store = store;
        DataContext = this;
        List.ItemsSource = Items;

        CopyCommand = new RoutedCommand();
        CopyPlainCommand = new RoutedCommand();
        CommandBindings.Add(new CommandBinding(CopyCommand, async (_, __) => await CopySelected(false)));
        CommandBindings.Add(new CommandBinding(CopyPlainCommand, async (_, __) => await CopySelected(true)));

        Loaded += async (_, __) => await ReloadAsync();
        Activated += async (_, __) => { if (string.IsNullOrWhiteSpace(SearchBox.Text)) await ReloadAsync(); };

        SearchBox.KeyUp += async (_, __) =>
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text)) { await ReloadAsync(); return; }
            await SearchAsync(SearchBox.Text);
        };

        List.MouseDoubleClick += async (_, __) => await CopySelected(false);
        List.PreviewKeyDown += async (_, e) =>
        {
            if (e.Key == Key.Enter) { await CopySelected(false); e.Handled = true; }
        };

        ItemBus.Captured += async (_, __) => { if (IsVisible && string.IsNullOrWhiteSpace(SearchBox.Text)) await ReloadAsync(); };
    }

    private async Task ReloadAsync()
    {
        Items.Clear();
        await foreach (var it in _store.LatestAsync(50))
            Items.Add(new HistoryRow { Time = it.Utc.ToLocalTime(), Preview = it.Text ?? "[non-text]", Item = it });
        if (Items.Count > 0) List.SelectedIndex = 0;
    }

    private async Task SearchAsync(string q)
    {
        Items.Clear();
        await foreach (var it in _store.SearchAsync(q, 50))
            Items.Add(new HistoryRow { Time = it.Utc.ToLocalTime(), Preview = it.Text ?? "[non-text]", Item = it });
        if (Items.Count > 0) List.SelectedIndex = 0;
    }

    private async void CopyMenu_Click(object sender, RoutedEventArgs e) => await CopySelected(false);
    private async void CopyPlainMenu_Click(object sender, RoutedEventArgs e) => await CopySelected(true);

    private async Task CopySelected(bool plain)
    {
        if (List.SelectedItem is not HistoryRow row) return;
        var it = row.Item;

        // v1: only text. (HTML/RTF/Image come later.)
        var text = it.Text ?? "";
        if (plain) text = StripFormatting(text); // here it's already plain, but keeps API

        var ok = await ClipboardHelper.TrySetTextAsync(text);
        if (ok) Hide(); // copy succeeded → close palette
        else System.Windows.MessageBox.Show("Could not access the clipboard (another app is locking it). Try again.");
    }

    private static string StripFormatting(string s) => s; // placeholder for future HTML/RTF
}
