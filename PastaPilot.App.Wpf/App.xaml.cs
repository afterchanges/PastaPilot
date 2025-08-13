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

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        if (!EnsureSingleInstance()) return;
        EnsureAppData();

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddDbContext<ClipboardDbContext>(o => o.UseSqlite($"Data Source={DbPath}"));
                services.AddScoped<IClipboardStore, EfClipboardStore>();
                services.AddSingleton<MessageWindow>();
                services.AddSingleton<TrayService>();
                services.AddSingleton<HotkeyService>();
                services.AddHostedService<ClipboardWatcher>();
                services.AddTransient<PaletteWindow>();
            })
            .Build();

        await _host.StartAsync();

        _tray = _host.Services.GetRequiredService<TrayService>();
        _tray.Init();
    }

    private async void OnExit(object sender, ExitEventArgs e)
    {
        if (_host is not null) await _host.StopAsync();
        _host?.Dispose();
        SingleInstanceMutex.ReleaseMutex();
    }
}
