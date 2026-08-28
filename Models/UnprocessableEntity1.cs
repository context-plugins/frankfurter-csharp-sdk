using System.Text.Json.Serialization;
using Frankfurter.Core.Models;

namespace Frankfurter.Models;

public record UnprocessableEntity1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
