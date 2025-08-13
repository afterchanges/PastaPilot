using System.IO;
using System.Windows;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using PastaPilot.Infrastructure;
using PastaPilot.Domain;

namespace PastaPilot.App.Wpf;

public partial class App : System.Windows.Application
{
    private IHost? _host;
    private TrayService? _tray;

    private static string DbPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PastaPilot", "clipboard.db");

    private static void EnsureAppData()
    {
        var dir = Path.GetDirectoryName(DbPath)!;
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
    }

    private static readonly Mutex SingleInstanceMutex = new(false, "PastaPilot.SingleInstance");

    private bool EnsureSingleInstance()
    {
        if (!SingleInstanceMutex.WaitOne(0))
        {
            System.Windows.MessageBox.Show("Clipboard Pilot is already running.", "Clipboard Pilot");
            Shutdown();
            return false;
        }
        return true;
    }

    public void Notify(string text) => _tray?.ShowBalloon(text);


    private async void OnStartup(object sender, StartupEventArgs e)
    {
        if (!EnsureSingleInstance()) return;
        EnsureAppData();

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddDbContext<PastaPilot.Infrastructure.ClipboardDbContext>(o => o.UseSqlite($"Data Source={DbPath}"));
                services.AddScoped<PastaPilot.Domain.IClipboardStore, PastaPilot.Infrastructure.EfClipboardStore>();
                services.AddSingleton<PastaPilot.App.Wpf.MessageWindow>();
                services.AddSingleton<PastaPilot.App.Wpf.TrayService>();
                services.AddSingleton<PastaPilot.App.Wpf.HotkeyService>();
                services.AddTransient<PastaPilot.App.Wpf.PaletteWindow>();
                services.AddHostedService<PastaPilot.App.Wpf.ClipboardWatcher>();
            })
            .Build();

        // Auto-create/update DB on first run
        using (var scope = _host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ClipboardDbContext>();
            await db.Database.MigrateAsync();
        }

        await _host.StartAsync();

        // Force-create HotkeyService so it calls MessageWindow.Show() and registers the hotkey
        _ = _host.Services.GetRequiredService<HotkeyService>();

        _tray = _host.Services.GetRequiredService<TrayService>();
        _tray.Init();
        _tray.ShowBalloon("Clipboard Pilot is running. Press Win+Shift+V.");
    }


    private async void OnExit(object sender, ExitEventArgs e)
    {
        if (_host is not null) await _host.StopAsync();
        _host?.Dispose();
        SingleInstanceMutex.ReleaseMutex();
    }
}
