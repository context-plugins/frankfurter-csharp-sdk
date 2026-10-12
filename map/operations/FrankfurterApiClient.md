<!-- Generated file — do not edit; regenerated with the SDK. -->

# FrankfurterApiClient — operations

Accessor: `client` · Source: `src/FrankfurterApi/FrankfurterApiClient.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrencies

- **Signature**: `GetCurrencies(GetCurrenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `scope` ← `Scope`, `providers` ← `Providers`
- **Returns**: `IReadOnlyList<Currency>`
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
- **Error**: `ApiException<GetCurrencyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFound1(out NotFound1)` [404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetCurrencyRequest` | `src/FrankfurterApi/Requests/GetCurrencyRequest.cs` |
| `CurrencyDetail` | `src/FrankfurterApi/Models/CurrencyDetail.cs` |
| `GetCurrencyError` | `src/FrankfurterApi/Errors/GetCurrencyError.cs` |
| `NotFound1` | `src/FrankfurterApi/Models/NotFound1.cs` |

### GetProviders

- **Signature**: `GetProviders(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Provider>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Provider` | `src/FrankfurterApi/Models/Provider.cs` |

### GetRate

- **Signature**: `GetRate(GetRateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Base`, `Quote`
- **Query params (wire ← C#)**: `date` ← `Date`, `providers` ← `Providers`
- **Returns**: `Rate`
- **Error**: `ApiException<GetRateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFound1(out NotFound1)` [404] · `TryGetUnprocessableEntity1(out UnprocessableEntity1)` [422] · `TryGetServiceUnavailable1(out ServiceUnavailable1)` [503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetRateRequest` | `src/FrankfurterApi/Requests/GetRateRequest.cs` |
| `Rate` | `src/FrankfurterApi/Models/Rate.cs` |
| `GetRateError` | `src/FrankfurterApi/Errors/GetRateError.cs` |
| `NotFound1` | `src/FrankfurterApi/Models/NotFound1.cs` |
| `UnprocessableEntity1` | `src/FrankfurterApi/Models/UnprocessableEntity1.cs` |
| `ServiceUnavailable1` | `src/FrankfurterApi/Models/ServiceUnavailable1.cs` |

### GetRates

- **Signature**: `GetRates(GetRatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `date` ← `Date`, `from` ← `From`, `to` ← `To`, `base` ← `Base`, `quotes` ← `Quotes`, `providers` ← `Providers`, `group` ← `Group`, `expand` ← `Expand`
- **Returns**: `IReadOnlyList<Rate>`
- **Error**: `ApiException<GetRatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFound1(out NotFound1)` [404] · `TryGetUnprocessableEntity1(out UnprocessableEntity1)` [422] · `TryGetServiceUnavailable1(out ServiceUnavailable1)` [503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetRatesRequest` | `src/FrankfurterApi/Requests/GetRatesRequest.cs` |
| `Group` | `src/FrankfurterApi/Models/Enums/Group.cs` |
| `Expand` | `src/FrankfurterApi/Models/Enums/Expand.cs` |
| `Rate` | `src/FrankfurterApi/Models/Rate.cs` |
| `GetRatesError` | `src/FrankfurterApi/Errors/GetRatesError.cs` |
| `NotFound1` | `src/FrankfurterApi/Models/NotFound1.cs` |
| `UnprocessableEntity1` | `src/FrankfurterApi/Models/UnprocessableEntity1.cs` |
| `ServiceUnavailable1` | `src/FrankfurterApi/Models/ServiceUnavailable1.cs` |

