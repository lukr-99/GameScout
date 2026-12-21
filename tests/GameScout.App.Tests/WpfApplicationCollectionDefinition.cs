namespace GameScout.App.Tests;

/// <summary>
/// The tests that create a WPF Application. A process may have just one, and WPF elements made on
/// other threads fail while it exists, so this collection runs alone and only one class uses it.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class WpfApplicationCollectionDefinition
{
    /// <summary>The collection name.</summary>
    public const string Name = "WPF Application";
}
