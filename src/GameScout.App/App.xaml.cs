using System.Windows;
using DotNetLib.Tray;
using GameScout.App.Composition;
using GameScout.App.Shell;
using GameScout.Core.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace GameScout.App;

/// <summary>
/// The WPF entry point: one instance per Windows user, the tray kit's resources, then the service
/// graph and the shell. A second launch wakes the running copy instead.
/// </summary>
public partial class App : Application
{
    private const string InstanceName = "GameScout";

    private SingleInstance? _instance;
    private ServiceProvider? _services;
    private AppShell? _shell;

    /// <inheritdoc/>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _instance = SingleInstance.TryAcquire(InstanceName);
        if (_instance is null)
        {
            SingleInstance.Knock(InstanceName);
            Shutdown();
            return;
        }

        TrayResources.Merge(Resources);
        StartupOptions options = StartupOptions.Parse(e.Args);
        _services = AppServices.Build(this, options);
        _shell = _services.GetRequiredService<AppShell>();
        _instance.Listen(() => Dispatcher.BeginInvoke(() => _shell?.ShowWindow()));
        _shell.Start(options.StartInTray);
    }

    /// <inheritdoc/>
    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        _instance?.Dispose();
        base.OnExit(e);
    }
}
