using System.Text.Json.Serialization;

namespace GameScout.Core.Sources.Epic;

internal sealed class EpicSearchStoreDto
{
    [JsonPropertyName("elements")]
    public IReadOnlyList<EpicElementDto>? Elements { get; init; }
}
