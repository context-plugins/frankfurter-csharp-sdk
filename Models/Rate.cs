using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Core.Validation.Attributes;

namespace FrankfurterApi.Models;

public record Rate
{
    /// <summary>
    /// The date of the rate
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Base currency code
    /// </summary>
    [JsonPropertyName("base")]
    public required string Base { get; init; }

    /// <summary>
    /// Quote currency code
    /// </summary>
    [JsonPropertyName("quote")]
    public required string Quote { get; init; }

    /// <summary>
    /// Exchange rate value
    /// </summary>
    [JsonPropertyName("rate")]
    [ExclusiveMinimum(0)]
    public required double RateValue { get; init; }

    /// <summary>
    /// Per-provider rates for this pair. Present only when <c>expand=providers</c> is set. Each entry has the provider's observation date and published rate (rebased to the row's base). Entries with <c>excluded: true</c> did not contribute to the blended <c>rate</c> — either flagged as outliers by the consensus filter, or overridden by a currency peg. Omitted on synthesized peg rows where no provider published the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providers")]
    public IReadOnlyList<Provider2>? Providers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
