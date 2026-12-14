using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FrankfurterApi.Core.ErrorResponse;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Models;

namespace FrankfurterApi.Errors;

public sealed class GetCurrencyError : ApiError
{
    private readonly Optional<NotFoundModel> _notFoundModelValue;

    private GetCurrencyError(Optional<NotFoundModel> notFoundModelValue, Optional<RawError> fallback) : base(fallback)
    {
        _notFoundModelValue = notFoundModelValue;
    }

    private static GetCurrencyError AsNotFoundModel(NotFoundModel value) =>
        new(Optional<NotFoundModel>.Some(value), default);

    private static GetCurrencyError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNotFoundModel([NotNullWhen(true)] out NotFoundModel? value) =>
        _notFoundModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<NotFoundModel, TResult> onNotFoundModel, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNotFoundModel(out var notFoundModelValue) => onNotFoundModel(notFoundModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCurrencyError)} holds no value.")
        };

    public void Match(Action<NotFoundModel> onNotFoundModel, Action<RawError> otherwise)
    {
        if (TryGetNotFoundModel(out var notFoundModelValue)) onNotFoundModel(notFoundModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCurrencyError)} holds no value.");
    }

    private static Task<GetCurrencyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<NotFoundModel>().As(AsNotFoundModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCurrencyError> Response { get; } = new(Create);
}
