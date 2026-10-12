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

    private static GetCurrencyError AsNotFound1(NotFound1 value) => new(Optional<NotFound1>.Some(value), default);

    private static GetCurrencyError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNotFound1(out NotFound1 value) => _notFound1Value.TryGetValue(out value);

    private static Task<GetCurrencyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<NotFound1>().As(AsNotFound1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCurrencyError> Response { get; } = new(Create);
}
