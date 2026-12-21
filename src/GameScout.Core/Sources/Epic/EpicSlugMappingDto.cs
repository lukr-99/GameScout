using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicSlugMappingDto
{
    [JsonPropertyName("pageSlug")]
    public string? PageSlug { get; init; }
}
