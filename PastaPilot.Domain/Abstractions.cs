namespace PastaPilot.Domain;

public interface IClipboardStore
{
    Task AddAsync(ClipboardItem item, CancellationToken cancellationToken = default);
    Task UpdateAsync(ClipboardItem item, CancellationToken cancellationToken = default);
    Task<ClipboardItem?> GetAsync(ItemId id, CancellationToken cancellationToken = default);
    IAsyncEnumerable<ClipboardItem> LatestAsync(int count, int skip = 0, CancellationToken cancellationToken = default);
    IAsyncEnumerable<ClipboardItem> SearchAsync(string query, int take, int skip = 0, CancellationToken cancellationToken = default);
    Task<int> PruneAsync(int keepLast, CancellationToken cancellationToken = default);
}

public interface IClipboardListener
{
    event EventHandler? OnClipboardChanged;
    void Start();
    void Stop();
}

public interface IClipboardPaster
{
    void Paste(ClipboardItem item, bool asPlainText = false);
}