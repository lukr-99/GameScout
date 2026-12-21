using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicDataDto
{
    [JsonPropertyName("Catalog")]
    public EpicCatalogDto? Catalog { get; init; }
}
