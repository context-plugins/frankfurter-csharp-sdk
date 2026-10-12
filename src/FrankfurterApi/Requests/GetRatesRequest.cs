using System;
using FrankfurterApi.Models.Enums;

namespace FrankfurterApi.Requests;

/// <summary>
/// The inputs of the GetRates operation.
/// </summary>
public sealed record GetRatesRequest
{
    /// <summary>
    /// Specific date (YYYY-MM-DD). Cannot be combined with from/to.
    /// </summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// Start of date range (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// End of date range (YYYY-MM-DD). Defaults to today.
    /// </summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>
    /// Base currency (default: EUR)
    /// </summary>
    public string Base { get; init; } = "EUR";

    /// <summary>
    /// Comma-separated list of quote currencies to include
    /// </summary>
    public string? Quotes { get; init; }

    /// <summary>
    /// Comma-separated list of data providers to include
    /// </summary>
    public string? Providers { get; init; }

    /// <summary>
    /// Downsample rates by time period. Only applies to date ranges.
    /// </summary>
    public Group? Group { get; init; }

    /// <summary>
    /// Comma-separated list of optional fields to include per record. Currently supports <c>providers</c>, which adds an array of <c>{ key, date, rate }</c> objects per record showing each provider's individual observation date and rate. Outliers excluded from the blend (and providers whose rate was overridden by a currency peg) are flagged with <c>excluded: true</c>. The field is omitted on synthesized peg rows where no provider published the quote. In CSV output, the <c>providers</c> column is encoded as <c>KEY:RATE</c> pairs joined by <c>|</c>, with a trailing <c>*</c> on excluded entries (e.g. <c>ECB:0.92|FED:1.50*</c>).
    /// </summary>
    public Expand? Expand { get; init; }
}
