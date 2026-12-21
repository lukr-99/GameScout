using DotNetLib.Core.Updating;
using GameScout.Core.Abstractions;
using GameScout.Core.Aggregation;
using GameScout.Core.Sources.CheapShark;
using GameScout.Core.Sources.Epic;
using GameScout.Core.Sources.GamerPower;
using GameScout.Core.Updating;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameScout.Core.DependencyInjection;

/// <summary>
/// Composable registration for the platform-neutral Core services. The host is responsible for
/// registering an <see cref="IHttpTextClient"/> before building the provider.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the giveaway/deal sources and their aggregators. Requires an
    /// <see cref="IHttpTextClient"/> to be registered by the caller.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional callback to set the starting locale/country.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddGameScoutCore(
        this IServiceCollection services,
        Action<GameScoutOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var options = new GameScoutOptions();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.TryAddSingleton(TimeProvider.System);

        // Free-game giveaway sources.
        services.AddSingleton<IGiveawaySource>(sp =>
            new EpicFreeGamesSource(sp.GetRequiredService<IHttpTextClient>(), options));
        services.AddSingleton<IGiveawaySource>(sp =>
            new GamerPowerSource(sp.GetRequiredService<IHttpTextClient>()));
        services.AddSingleton<IGiveawaySource>(sp =>
            new CheapSharkFreeGamesSource(sp.GetRequiredService<IHttpTextClient>()));

        // On-sale deal sources.
        services.AddSingleton<IDealSource>(sp =>
            new CheapSharkSource(sp.GetRequiredService<IHttpTextClient>()));

        // Aggregators (deps resolved from the registrations above).
        services.AddSingleton(sp => new GiveawayAggregator(
            sp.GetServices<IGiveawaySource>(),
            sp.GetRequiredService<TimeProvider>()));
        services.AddSingleton<DealAggregator>();

        return services;
    }

    /// <summary>
    /// Registers self-update: dotnetlib's <see cref="UpdateService"/> over GameScout's GitHub
    /// releases, and the <see cref="UpdateInstaller"/> that verifies and starts the installer. The
    /// host registers an <see cref="IInstallerLauncher"/> and an <see cref="IHttpTextClient"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="currentVersion">The running version as "X.Y.Z".</param>
    /// <param name="downloadHttp">A client with a timeout long enough for the installer download.</param>
    /// <param name="downloadDirectory">The private folder the installer is downloaded to.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddGameScoutUpdates(
        this IServiceCollection services,
        string currentVersion,
        HttpClient downloadHttp,
        string downloadDirectory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(currentVersion);
        ArgumentNullException.ThrowIfNull(downloadHttp);
        ArgumentException.ThrowIfNullOrWhiteSpace(downloadDirectory);

        services.AddSingleton<IReleaseSource>(_ => new GitHubReleaseSource(
            downloadHttp, GameScoutReleases.Owner, GameScoutReleases.Repository, GameScoutReleases.IsInstallerAsset));
        services.AddSingleton(sp => new UpdateService(sp.GetRequiredService<IReleaseSource>(), currentVersion, downloadHttp));
        services.AddSingleton(sp => new UpdateInstaller(
            sp.GetRequiredService<UpdateService>(),
            sp.GetRequiredService<IHttpTextClient>(),
            sp.GetRequiredService<IInstallerLauncher>(),
            downloadDirectory));
        return services;
    }
}
