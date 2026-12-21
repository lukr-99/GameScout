using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicDiscountSettingDto
{
    [JsonPropertyName("discountPercentage")]
    public int? DiscountPercentage { get; init; }
}
