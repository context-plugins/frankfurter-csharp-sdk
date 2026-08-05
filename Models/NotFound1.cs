using System.Text.Json.Serialization;

namespace FrankfurterApi.Models;

public record NotFound1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
