using PastaPilot.Domain;
using Microsoft.EntityFrameworkCore;

namespace PastaPilot.Infrastructure;

public sealed class EfClipboardStore(ClipboardDbContext dbContext) : IClipboardStore
{
    public async Task AddAsync(ClipboardItem item, CancellationToken cancellationToken = default)
    {
        dbContext.ClipboardItems.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(ClipboardItem item, CancellationToken cancellationToken = default)
    {
        dbContext.ClipboardItems.Update(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<ClipboardItem?> GetAsync(ItemId id, CancellationToken cancellationToken = default)
    {
        return await dbContext.ClipboardItems.FindAsync(id, cancellationToken);
    }

    public async IAsyncEnumerable<ClipboardItem> LatestAsync(int count, int skip = 0, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (var item in dbContext.ClipboardItems.OrderByDescending(x => x.Utc).Skip(skip).Take(count).AsAsyncEnumerable().WithCancellation(cancellationToken))
            yield return item;
    }

    public async IAsyncEnumerable<ClipboardItem> SearchAsync(string query, int take, int skip = 0, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var search = query.ToLowerInvariant();
        await foreach (var item in dbContext.ClipboardItems
                .Where(x => (x.Text != null && x.Text.ToLowerInvariant().Contains(search)) ||
                (x.Html != null && x.Html.ToLowerInvariant().Contains(search)) ||
                (x.Rtf != null && x.Rtf.ToLowerInvariant().Contains(search)))
                .OrderByDescending(x => x.Utc)
                .Skip(skip)
                .Take(take)
                .AsAsyncEnumerable()
                .WithCancellation(cancellationToken))
            yield return item;
    }

    public async Task<int> PruneAsync(int keepLast, CancellationToken cancellationToken = default)
    {
        var items = await dbContext.ClipboardItems.OrderByDescending(x => x.Utc).Skip(keepLast).ToListAsync(cancellationToken);
        if (items.Count == 0)
        {
            return 0;
        }
        dbContext.ClipboardItems.RemoveRange(items);
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}