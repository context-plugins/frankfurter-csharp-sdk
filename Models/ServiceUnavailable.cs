using System.Text.Json.Serialization;
using FrankfurterApi.Core.Models;

namespace FrankfurterApi.Models;

public record ServiceUnavailable
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
