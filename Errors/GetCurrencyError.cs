using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FrankfurterApi.Core.ErrorResponse;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Models;

namespace FrankfurterApi.Errors;

public sealed class GetCurrencyError : ApiError
{
    private readonly Optional<NotFound1> _notFound1Value;

    private GetCurrencyError(Optional<NotFound1> notFound1Value, Optional<RawError> fallback) : base(fallback)
    {
        _notFound1Value = notFound1Value;
    }

    private static GetCurrencyError AsNotFound1(NotFound1 value) =>
        new(Optional<NotFound1>.Some(value), default);

    private static GetCurrencyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNotFound1(out NotFound1 value) => _notFound1Value.TryGetValue(out value);

    internal static Task<GetCurrencyError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            404 => FromJson<NotFound1>(response, ct).As(AsNotFound1),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCurrencyErrorResponse : IErrorResponse<GetCurrencyError>
{
    public static GetCurrencyErrorResponse Instance { get; } = new();

    private GetCurrencyErrorResponse()
    {
    }

    public Task<GetCurrencyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCurrencyError.Create(response, ct);
}
