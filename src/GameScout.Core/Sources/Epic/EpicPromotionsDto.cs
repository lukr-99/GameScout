using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicPromotionsDto
{
    [JsonPropertyName("data")]
    public EpicDataDto? Data { get; init; }
}
