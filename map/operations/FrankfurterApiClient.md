<!-- Generated file — do not edit; regenerated with the SDK. -->

# FrankfurterApiClient — operations

Accessor: `client` · Source: `src/FrankfurterApi/FrankfurterApiClient.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrencies

- **Signature**: `GetCurrencies(GetCurrenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `scope` ← `Scope`, `providers` ← `Providers`
- **Returns**: `IReadOnlyList<Currency>`
- **Result**: `Task<ApiResult<IReadOnlyList<Currency>, RawError>> GetCurrenciesAsResult(GetCurrenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCurrenciesRequest` | `src/FrankfurterApi/Requests/GetCurrenciesRequest.cs` |
| `Scope` | `src/FrankfurterApi/Models/Enums/Scope.cs` |
| `Currency` | `src/FrankfurterApi/Models/Currency.cs` |

### GetCurrency

- **Signature**: `GetCurrency(GetCurrencyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Code`
- **Returns**: `CurrencyDetail`
- **Result**: `Task<ApiResult<CurrencyDetail, GetCurrencyError>> GetCurrencyAsResult(GetCurrencyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCurrencyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFoundModel([NotNullWhen(true)] out NotFoundModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrencyRequest` | `src/FrankfurterApi/Requests/GetCurrencyRequest.cs` |
| `CurrencyDetail` | `src/FrankfurterApi/Models/CurrencyDetail.cs` |
| `GetCurrencyError` | `src/FrankfurterApi/Errors/GetCurrencyError.cs` |
| `NotFoundModel` | `src/FrankfurterApi/Models/NotFoundModel.cs` |

### GetProviders

- **Signature**: `GetProviders(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Provider>`
- **Result**: `Task<ApiResult<IReadOnlyList<Provider>, RawError>> GetProvidersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Provider` | `src/FrankfurterApi/Models/Provider.cs` |

### GetRate

- **Signature**: `GetRate(GetRateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Base`, `Quote`
- **Query params (wire ← C#)**: `date` ← `Date`, `providers` ← `Providers`
- **Returns**: `Rate`
- **Result**: `Task<ApiResult<Rate, GetRateError>> GetRateAsResult(GetRateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFoundModel([NotNullWhen(true)] out NotFoundModel? value)` [404] · `TryGetUnprocessableEntityModel([NotNullWhen(true)] out UnprocessableEntityModel? value)` [422] · `TryGetServiceUnavailableModel([NotNullWhen(true)] out ServiceUnavailableModel? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRateRequest` | `src/FrankfurterApi/Requests/GetRateRequest.cs` |
| `Rate` | `src/FrankfurterApi/Models/Rate.cs` |
| `GetRateError` | `src/FrankfurterApi/Errors/GetRateError.cs` |
| `NotFoundModel` | `src/FrankfurterApi/Models/NotFoundModel.cs` |
| `UnprocessableEntityModel` | `src/FrankfurterApi/Models/UnprocessableEntityModel.cs` |
| `ServiceUnavailableModel` | `src/FrankfurterApi/Models/ServiceUnavailableModel.cs` |

### GetRates

- **Signature**: `GetRates(GetRatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `date` ← `Date`, `from` ← `From`, `to` ← `To`, `base` ← `Base`, `quotes` ← `Quotes`, `providers` ← `Providers`, `group` ← `Group`, `expand` ← `Expand`
- **Returns**: `IReadOnlyList<Rate>`
- **Result**: `Task<ApiResult<IReadOnlyList<Rate>, GetRatesError>> GetRatesAsResult(GetRatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFoundModel([NotNullWhen(true)] out NotFoundModel? value)` [404] · `TryGetUnprocessableEntityModel([NotNullWhen(true)] out UnprocessableEntityModel? value)` [422] · `TryGetServiceUnavailableModel([NotNullWhen(true)] out ServiceUnavailableModel? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRatesRequest` | `src/FrankfurterApi/Requests/GetRatesRequest.cs` |
| `Group` | `src/FrankfurterApi/Models/Enums/Group.cs` |
| `Expand` | `src/FrankfurterApi/Models/Enums/Expand.cs` |
| `Rate` | `src/FrankfurterApi/Models/Rate.cs` |
| `GetRatesError` | `src/FrankfurterApi/Errors/GetRatesError.cs` |
| `NotFoundModel` | `src/FrankfurterApi/Models/NotFoundModel.cs` |
| `UnprocessableEntityModel` | `src/FrankfurterApi/Models/UnprocessableEntityModel.cs` |
| `ServiceUnavailableModel` | `src/FrankfurterApi/Models/ServiceUnavailableModel.cs` |

