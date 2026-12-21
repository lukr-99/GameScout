using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicCatalogDto
{
    [JsonPropertyName("searchStore")]
    public EpicSearchStoreDto? SearchStore { get; init; }
}
