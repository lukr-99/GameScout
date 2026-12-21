using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicOfferGroupDto
{
    [JsonPropertyName("promotionalOffers")]
    public IReadOnlyList<EpicOfferDto>? PromotionalOffers { get; init; }
}
