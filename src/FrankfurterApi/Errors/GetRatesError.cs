using System.Threading.Tasks;
using FrankfurterApi.Core.ErrorResponse;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Models;

namespace FrankfurterApi.Errors;

public sealed class GetRatesError : ApiError
{
    private readonly Optional<UnprocessableEntity1> _unprocessableEntity1Value;

    private readonly Optional<NotFound1> _notFound1Value;

    private readonly Optional<ServiceUnavailable1> _serviceUnavailable1Value;

    private GetRatesError(Optional<UnprocessableEntity1> unprocessableEntity1Value,
        Optional<NotFound1> notFound1Value,
        Optional<ServiceUnavailable1> serviceUnavailable1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _unprocessableEntity1Value = unprocessableEntity1Value;
        _notFound1Value = notFound1Value;
        _serviceUnavailable1Value = serviceUnavailable1Value;
    }

    private static GetRatesError AsUnprocessableEntity1(UnprocessableEntity1 value) =>
        new(Optional<UnprocessableEntity1>.Some(value), default, default, default);

    private static GetRatesError AsNotFound1(NotFound1 value) =>
        new(default, Optional<NotFound1>.Some(value), default, default);

    private static GetRatesError AsServiceUnavailable1(ServiceUnavailable1 value) =>
        new(default, default, Optional<ServiceUnavailable1>.Some(value), default);

    private static GetRatesError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetUnprocessableEntity1(out UnprocessableEntity1 value) =>
        _unprocessableEntity1Value.TryGetValue(out value);

    public bool TryGetNotFound1(out NotFound1 value) => _notFound1Value.TryGetValue(out value);

    public bool TryGetServiceUnavailable1(out ServiceUnavailable1 value) =>
        _serviceUnavailable1Value.TryGetValue(out value);

    private static Task<GetRatesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<NotFound1>().As(AsNotFound1),
            422 => response.Json<UnprocessableEntity1>().As(AsUnprocessableEntity1),
            503 => response.Json<ServiceUnavailable1>().As(AsServiceUnavailable1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRatesError> Response { get; } = new(Create);
}
