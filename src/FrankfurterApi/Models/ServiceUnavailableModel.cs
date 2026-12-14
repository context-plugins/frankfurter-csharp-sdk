using System.Text.Json.Serialization;
using FrankfurterApi.Core.Models;

namespace FrankfurterApi.Models;

public record ServiceUnavailableModel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
