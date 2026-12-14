using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Extensions;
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
    public required string Base
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Quote currency code
    /// </summary>
    [JsonPropertyName("quote")]
    public required string Quote
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public IReadOnlyList<ProviderRate>? Providers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Date.ValueEquals(other.Date)
            && Base.ValueEquals(other.Base)
            && Quote.ValueEquals(other.Quote)
            && RateValue.ValueEquals(other.RateValue)
            && Providers.ValueEquals(other.Providers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Date);
        hash.AddValue(Base);
        hash.AddValue(Quote);
        hash.AddValue(RateValue);
        hash.AddValue(Providers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
