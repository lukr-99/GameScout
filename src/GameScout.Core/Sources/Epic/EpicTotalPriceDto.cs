using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicTotalPriceDto
{
    [JsonPropertyName("originalPrice")]
    public long OriginalPrice { get; init; }

    [JsonPropertyName("discountPrice")]
    public long DiscountPrice { get; init; }

    [JsonPropertyName("fmtPrice")]
    public EpicFmtPriceDto? FmtPrice { get; init; }
}
