using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicPriceDto
{
    [JsonPropertyName("totalPrice")]
    public EpicTotalPriceDto? TotalPrice { get; init; }
}
