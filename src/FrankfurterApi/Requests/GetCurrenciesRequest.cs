using FrankfurterApi.Models.Enums;

namespace FrankfurterApi.Requests;

/// <summary>
/// The inputs of the GetCurrencies operation.
/// </summary>
public sealed record GetCurrenciesRequest
{
    /// <summary>
    /// Set to 'all' to include legacy currencies
    /// </summary>
    public Scope? Scope { get; init; }

    /// <summary>
    /// Comma-separated list of data providers to include
    /// </summary>
    public string? Providers { get; init; }
}
