using System.Text.Json.Serialization;

namespace FrankfurterApi.Models;

public record ServiceUnavailable
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
