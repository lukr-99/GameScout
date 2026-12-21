using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicPromotionsBlockDto
{
    [JsonPropertyName("promotionalOffers")]
    public IReadOnlyList<EpicOfferGroupDto>? PromotionalOffers { get; init; }

    [JsonPropertyName("upcomingPromotionalOffers")]
    public IReadOnlyList<EpicOfferGroupDto>? UpcomingPromotionalOffers { get; init; }
}
