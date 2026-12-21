using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicFmtPriceDto
{
    [JsonPropertyName("originalPrice")]
    public string? OriginalPrice { get; init; }
}
