using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PastaPilot.Domain;

namespace PastaPilot.Infrastructure;

public sealed class ClipboardDbContextFactory : IDesignTimeDbContextFactory<ClipboardDbContext>
{
    public ClipboardDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ClipboardDbContext>();
        optionsBuilder.UseSqlite("Data Source=clipboard.db");
        return new ClipboardDbContext(optionsBuilder.Options);
    }
}