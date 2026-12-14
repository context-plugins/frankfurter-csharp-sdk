using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Extensions;
using FrankfurterApi.Core.Models;

namespace FrankfurterApi.Models;

public record CurrencyDetail
{
    /// <summary>
    /// ISO 4217 currency code
    /// </summary>
    [JsonPropertyName("iso_code")]
    public required string IsoCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 4217 numeric code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iso_numeric")]
    public string? IsoNumeric { get; init; }

    /// <summary>
    /// Full currency name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Currency symbol
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbol")]
    public string? Symbol { get; init; }

    /// <summary>
    /// Provider keys that publish this currency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providers")]
    public IReadOnlyList<string>? Providers { get; init; }

    /// <summary>
    /// Peg metadata, present only for pegged currencies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("peg")]
    public Peg? Peg { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CurrencyDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsoCode.ValueEquals(other.IsoCode)
            && IsoNumeric.ValueEquals(other.IsoNumeric)
            && Name.ValueEquals(other.Name)
            && Symbol.ValueEquals(other.Symbol)
            && Providers.ValueEquals(other.Providers)
            && Peg.ValueEquals(other.Peg)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsoCode);
        hash.AddValue(IsoNumeric);
        hash.AddValue(Name);
        hash.AddValue(Symbol);
        hash.AddValue(Providers);
        hash.AddValue(Peg);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
