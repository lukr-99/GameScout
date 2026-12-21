using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicCatalogNsDto
{
    [JsonPropertyName("mappings")]
    public IReadOnlyList<EpicSlugMappingDto>? Mappings { get; init; }
}
