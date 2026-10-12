namespace FrankfurterApi.Requests;

/// <summary>
/// The inputs of the GetCurrency operation.
/// </summary>
public sealed record GetCurrencyRequest
{
    public required string Code { get; init; }
}
