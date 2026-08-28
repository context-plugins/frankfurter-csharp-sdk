using System.Text.Json.Serialization;
using Frankfurter.Core.Models;
using Frankfurter.Core.Validation;
using Frankfurter.Core.Validation.Attributes;

namespace Frankfurter.Models;

/// <summary>
/// Peg metadata, present only for pegged currencies
/// </summary>
public record Peg
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("base")]
    public string? Base { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate")]
    public double? Rate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authority")]
    public string? Authority { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    [Format(FormatKind.Uri)]
    public string? Source { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
