using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicElementDto
{
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("productSlug")]
    public string? ProductSlug { get; init; }

    [JsonPropertyName("urlSlug")]
    public string? UrlSlug { get; init; }

    [JsonPropertyName("offerMappings")]
    public IReadOnlyList<EpicSlugMappingDto>? OfferMappings { get; init; }

    [JsonPropertyName("catalogNs")]
    public EpicCatalogNsDto? CatalogNs { get; init; }

    [JsonPropertyName("price")]
    public EpicPriceDto? Price { get; init; }

    [JsonPropertyName("promotions")]
    public EpicPromotionsBlockDto? Promotions { get; init; }

    [JsonPropertyName("keyImages")]
    public IReadOnlyList<EpicKeyImageDto>? KeyImages { get; init; }
}
