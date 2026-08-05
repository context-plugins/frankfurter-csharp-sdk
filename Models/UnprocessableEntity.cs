using System.Text.Json.Serialization;

namespace FrankfurterApi.Models;

public record UnprocessableEntity
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
