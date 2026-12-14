using System;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Core.Validation.Attributes;

namespace FrankfurterApi.Models;

public record ProviderRate
{
    /// <summary>
    /// Provider key
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider observation date used for this entry
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Provider's rate, rebased to the row's base
    /// </summary>
    [JsonPropertyName("rate")]
    [ExclusiveMinimum(0)]
    public required double Rate { get; init; }

    /// <summary>
    /// Present and true when this entry did not contribute to the blended rate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excluded")]
    public bool? Excluded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
