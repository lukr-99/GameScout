using GameScout.Core.Abstractions;
using GameScout.Core.Games;

namespace GameScout.App.Tests;

/// <summary>A deal source with nothing in it, so the windows build without the network.</summary>
internal sealed class EmptyDealSource : IDealSource
{
    public string Name => "Empty";

    public Task<IReadOnlyList<GameDeal>> GetDealsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<GameDeal>>([]);
}
