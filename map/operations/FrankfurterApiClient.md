<!-- Generated file — do not edit; regenerated with the SDK. -->

# FrankfurterApiClient — operations

Accessor: `client` · Source: `FrankfurterApiClient.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCurrencies

- **Signature**: `GetCurrencies(Scope? scope, string? providers, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `scope` — nullable, no default → **must pass explicitly**
  - `providers` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `scope` ← `scope`, `providers` ← `providers`
- **Returns**: `IReadOnlyList<Currency>`
- **Error**: `SdkException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Scope` | `Models/Enums/Scope.cs` |
| `Currency` | `Models/Currency.cs` |

### GetCurrency

- **Signature**: `GetCurrency(string code, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `CurrencyDetail`
- **Error**: `SdkException<GetCurrencyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFound1(out NotFound1)` [404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CurrencyDetail` | `Models/CurrencyDetail.cs` |
| `GetCurrencyError` | `Errors/GetCurrencyError.cs` |
| `NotFound1` | `Models/NotFound1.cs` |

### GetProviders

- **Signature**: `GetProviders(RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Provider>`
- **Error**: `SdkException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Provider` | `Models/Provider.cs` |

### GetRate

- **Signature**: `GetRate(string @base, string quote, DateTimeOffset? date, string? providers, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `date` — nullable, no default → **must pass explicitly**
  - `providers` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `date` ← `date`, `providers` ← `providers`
- **Returns**: `Rate`
- **Error**: `SdkException<GetRateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFound1(out NotFound1)` [404] · `TryGetUnprocessableEntity1(out UnprocessableEntity1)` [422] · `TryGetServiceUnavailable1(out ServiceUnavailable1)` [503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Rate` | `Models/Rate.cs` |
| `GetRateError` | `Errors/GetRateError.cs` |
| `NotFound1` | `Models/NotFound1.cs` |
| `UnprocessableEntity1` | `Models/UnprocessableEntity1.cs` |
| `ServiceUnavailable1` | `Models/ServiceUnavailable1.cs` |

### GetRates

- **Signature**: `GetRates(DateTimeOffset? date, DateTimeOffset? from, DateTimeOffset? to, string? quotes, string? providers, Group? group, Expand? expand, string? @base = "EUR", RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - 7 params (`date` … `expand`) — nullable, no default → **must pass explicitly** (pass `null` to skip)
  - defaults: `@base` = `"EUR"`
- **Query params (wire ← C#)**: `date` ← `date`, `from` ← `from`, `to` ← `to`, `base` ← `@base`, `quotes` ← `quotes`, `providers` ← `providers`, `group` ← `group`, `expand` ← `expand`
- **Returns**: `IReadOnlyList<Rate>`
- **Error**: `SdkException<GetRatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotFound1(out NotFound1)` [404] · `TryGetUnprocessableEntity1(out UnprocessableEntity1)` [422] · `TryGetServiceUnavailable1(out ServiceUnavailable1)` [503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Group` | `Models/Enums/Group.cs` |
| `Expand` | `Models/Enums/Expand.cs` |
| `Rate` | `Models/Rate.cs` |
| `GetRatesError` | `Errors/GetRatesError.cs` |
| `NotFound1` | `Models/NotFound1.cs` |
| `UnprocessableEntity1` | `Models/UnprocessableEntity1.cs` |
| `ServiceUnavailable1` | `Models/ServiceUnavailable1.cs` |

