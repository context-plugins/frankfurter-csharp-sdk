using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Extensions;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Core.Validation;
using FrankfurterApi.Core.Validation.Attributes;
using FrankfurterApi.Models.Enums;

namespace FrankfurterApi.Models;

public record Provider
{
    /// <summary>
    /// Provider identifier
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Full provider name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country_code")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// Official rate type as used by the source
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate_type")]
    public string? RateType { get; init; }

    /// <summary>
    /// Base currency for published rates
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pivot_currency")]
    public string? PivotCurrency { get; init; }

    /// <summary>
    /// Link to the data source
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_url")]
    [Format(FormatKind.Uri)]
    public string? DataUrl { get; init; }

    /// <summary>
    /// Link to terms of use
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terms_url")]
    [Format(FormatKind.Uri)]
    public string? TermsUrl { get; init; }

    /// <summary>
    /// Earliest available date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_date")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Latest available date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end_date")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// How often the provider publishes rates. Determines the unit of publishes_missed: a count of days, ISO weeks, or calendar months. Null for historical-only providers with no scheduled cadence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publish_cadence")]
    public PublishCadence? PublishCadence { get; init; }

    /// <summary>
    /// Number of expected publishes missed since end_date, in units of publish_cadence. For daily providers, counts scheduled publish days strictly between end_date and today. For weekly and monthly providers, counts ISO weeks or calendar months between the latest imported bucket and the bucket whose publish window has already started. Null when the provider has no scheduled cadence or no imported data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishes_missed")]
    [Minimum(0)]
    public int? PublishesMissed { get; init; }

    /// <summary>
    /// Currency codes covered by this provider
    /// </summary>
    [JsonPropertyName("currencies")]
    public required IReadOnlyList<string> Currencies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Provider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Name.ValueEquals(other.Name)
            && CountryCode.ValueEquals(other.CountryCode)
            && RateType.ValueEquals(other.RateType)
            && PivotCurrency.ValueEquals(other.PivotCurrency)
            && DataUrl.ValueEquals(other.DataUrl)
            && TermsUrl.ValueEquals(other.TermsUrl)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && PublishCadence.ValueEquals(other.PublishCadence)
            && PublishesMissed.ValueEquals(other.PublishesMissed)
            && Currencies.ValueEquals(other.Currencies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Name);
        hash.AddValue(CountryCode);
        hash.AddValue(RateType);
        hash.AddValue(PivotCurrency);
        hash.AddValue(DataUrl);
        hash.AddValue(TermsUrl);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(PublishCadence);
        hash.AddValue(PublishesMissed);
        hash.AddValue(Currencies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
