using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FrankfurterApi.Core.ErrorResponse;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Models;

namespace FrankfurterApi.Errors;

public sealed class GetRatesError : ApiError
{
    private readonly Optional<NotFoundModel> _notFoundModelValue;

    private readonly Optional<ServiceUnavailableModel> _serviceUnavailableModelValue;

    private readonly Optional<UnprocessableEntityModel> _unprocessableEntityModelValue;

    private GetRatesError(Optional<NotFoundModel> notFoundModelValue,
        Optional<ServiceUnavailableModel> serviceUnavailableModelValue,
        Optional<UnprocessableEntityModel> unprocessableEntityModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _notFoundModelValue = notFoundModelValue;
        _serviceUnavailableModelValue = serviceUnavailableModelValue;
        _unprocessableEntityModelValue = unprocessableEntityModelValue;
    }

    private static GetRatesError AsNotFoundModel(NotFoundModel value) =>
        new(Optional<NotFoundModel>.Some(value), default, default, default);

    private static GetRatesError AsServiceUnavailableModel(ServiceUnavailableModel value) =>
        new(default, Optional<ServiceUnavailableModel>.Some(value), default, default);

    private static GetRatesError AsUnprocessableEntityModel(UnprocessableEntityModel value) =>
        new(default, default, Optional<UnprocessableEntityModel>.Some(value), default);

    private static GetRatesError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetNotFoundModel([NotNullWhen(true)] out NotFoundModel? value) =>
        _notFoundModelValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableModel([NotNullWhen(true)] out ServiceUnavailableModel? value) =>
        _serviceUnavailableModelValue.TryGetValue(out value);

    public bool TryGetUnprocessableEntityModel([NotNullWhen(true)] out UnprocessableEntityModel? value) =>
        _unprocessableEntityModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<NotFoundModel, TResult> onNotFoundModel,
        Func<ServiceUnavailableModel, TResult> onServiceUnavailableModel,
        Func<UnprocessableEntityModel, TResult> onUnprocessableEntityModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNotFoundModel(out var notFoundModelValue) => onNotFoundModel(notFoundModelValue),
            _ when TryGetServiceUnavailableModel(out var serviceUnavailableModelValue) => onServiceUnavailableModel(
                serviceUnavailableModelValue),
            _ when TryGetUnprocessableEntityModel(out var unprocessableEntityModelValue) => onUnprocessableEntityModel(
                unprocessableEntityModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetRatesError)} holds no value.")
        };

    public void Match(Action<NotFoundModel> onNotFoundModel,
        Action<ServiceUnavailableModel> onServiceUnavailableModel,
        Action<UnprocessableEntityModel> onUnprocessableEntityModel,
        Action<RawError> otherwise)
    {
        if (TryGetNotFoundModel(out var notFoundModelValue)) onNotFoundModel(notFoundModelValue);
        else if (TryGetServiceUnavailableModel(out var serviceUnavailableModelValue)) onServiceUnavailableModel(
            serviceUnavailableModelValue);
        else if (TryGetUnprocessableEntityModel(out var unprocessableEntityModelValue)) onUnprocessableEntityModel(
            unprocessableEntityModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetRatesError)} holds no value.");
    }

    private static Task<GetRatesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<NotFoundModel>().As(AsNotFoundModel),
            422 => response.Json<UnprocessableEntityModel>().As(AsUnprocessableEntityModel),
            503 => response.Json<ServiceUnavailableModel>().As(AsServiceUnavailableModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRatesError> Response { get; } = new(Create);
}
