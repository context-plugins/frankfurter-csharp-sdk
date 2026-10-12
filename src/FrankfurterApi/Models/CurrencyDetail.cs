using System.Collections.Generic;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Models;

namespace FrankfurterApi.Models;

public record CurrencyDetail
{
    /// <summary>
    /// ISO 4217 currency code
    /// </summary>
    [JsonPropertyName("iso_code")]
    public required string IsoCode { get; init; }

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
    public required string Name { get; init; }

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
}
