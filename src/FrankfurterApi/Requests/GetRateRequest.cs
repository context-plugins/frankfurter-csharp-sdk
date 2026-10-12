using System;

namespace FrankfurterApi.Requests;

/// <summary>
/// The inputs of the GetRate operation.
/// </summary>
public sealed record GetRateRequest
{
    public required string Base { get; init; }

    public required string Quote { get; init; }

    /// <summary>
    /// Specific date (YYYY-MM-DD). Cannot be combined with from/to.
    /// </summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// Comma-separated list of data providers to include
    /// </summary>
    public string? Providers { get; init; }
}
