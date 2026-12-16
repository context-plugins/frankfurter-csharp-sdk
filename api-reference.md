# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [FrankfurterApiClient](src/FrankfurterApi/FrankfurterApiClient.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Currency&gt;&gt; GetCurrencies(GetCurrenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns available currencies with their names and date ranges. By default, only active currencies are included.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GetCurrencies(new GetCurrenciesRequest { Providers = "ECB,TCMB" });
    // TODO: Handle 'response' of type IReadOnlyList<Currency>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GetCurrenciesAsResult(new GetCurrenciesRequest { Providers = "ECB,TCMB" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Currency>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrenciesRequest](src/FrankfurterApi/Requests/GetCurrenciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Currency](src/FrankfurterApi/Models/Currency.cs)&gt;</code>

**OnError**: <code>[ApiException](src/FrankfurterApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FrankfurterApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Currency&gt;, RawError&gt;&gt; GetCurrenciesAsResult(GetCurrenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CurrencyDetail&gt; GetCurrency(GetCurrencyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for a single currency, including provider information or peg metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GetCurrency(new GetCurrencyRequest { Code = "USD" });
    // TODO: Handle 'response' of type CurrencyDetail
}
catch (ApiException<GetCurrencyError> ex)
{
    if (ex.Error.TryGetNotFoundModel(out var error))
    {
        // TODO: Handle 'error' of type NotFoundModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GetCurrencyAsResult(new GetCurrencyRequest { Code = "USD" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CurrencyDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNotFoundModel(out var payload))
    {
        // TODO: Handle 'payload' of type NotFoundModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrencyRequest](src/FrankfurterApi/Requests/GetCurrencyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CurrencyDetail](src/FrankfurterApi/Models/CurrencyDetail.cs)</code>

**OnError**: <code>[ApiException](src/FrankfurterApi/Core/Exceptions/ApiException.cs)&lt;[GetCurrencyError](src/FrankfurterApi/Errors/GetCurrencyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CurrencyDetail, GetCurrencyError&gt;&gt; GetCurrencyAsResult(GetCurrencyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Provider&gt;&gt; GetProviders(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns available exchange rate data providers with their base currency.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GetProviders();
    // TODO: Handle 'response' of type IReadOnlyList<Provider>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GetProvidersAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Provider>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Provider](src/FrankfurterApi/Models/Provider.cs)&gt;</code>

**OnError**: <code>[ApiException](src/FrankfurterApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FrankfurterApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Provider&gt;, RawError&gt;&gt; GetProvidersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Rate&gt; GetRate(GetRateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the blended exchange rate for a single currency pair. Without a date param, returns the latest rate. A same-currency pair returns the identity rate of 1.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GetRate(new GetRateRequest
    {
        Base = "EUR",
        Quote = "USD",
        Date = DateTimeOffset.Parse("2024-01-15T00:00:00Z"),
        Providers = "ECB,TCMB",
    });
    // TODO: Handle 'response' of type Rate
}
catch (ApiException<GetRateError> ex)
{
    if (ex.Error.TryGetNotFoundModel(out var error))
    {
        // TODO: Handle 'error' of type NotFoundModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GetRateAsResult(new GetRateRequest
{
    Base = "EUR",
    Quote = "USD",
    Date = DateTimeOffset.Parse("2024-01-15T00:00:00Z"),
    Providers = "ECB,TCMB",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Rate
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNotFoundModel(out var payload))
    {
        // TODO: Handle 'payload' of type NotFoundModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRateRequest](src/FrankfurterApi/Requests/GetRateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Rate](src/FrankfurterApi/Models/Rate.cs)</code>

**OnError**: <code>[ApiException](src/FrankfurterApi/Core/Exceptions/ApiException.cs)&lt;[GetRateError](src/FrankfurterApi/Errors/GetRateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Rate, GetRateError&gt;&gt; GetRateAsResult(GetRateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Rate&gt;&gt; GetRates(GetRatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns exchange rates blended across providers. Without date params, returns the latest rates. Each record is a single currency pair. The response includes an identity record for the base currency (base equals quote, rate 1), subject to the quotes filter like any other record. Daily date ranges of any length are served, including full history. Limit: requests using `providers` or `expand=providers` recompute the blend per date, so at daily granularity they return 422 for ranges longer than 5 years. With `providers` naming at most 5 providers, a `quotes` list of at most 5 currencies lifts the cap; without `providers`, `expand=providers` ranges compute every currency regardless of `quotes`, so aggregate with `group=week` or `group=month`, add `providers`, or split the range into shorter requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GetRates(new GetRatesRequest
    {
        Date = DateTimeOffset.Parse("2024-01-15T00:00:00Z"),
        From = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
        To = DateTimeOffset.Parse("2024-01-31T00:00:00Z"),
        Base = "USD",
        Quotes = "USD,GBP,JPY",
        Providers = "ECB,TCMB",
        Group = Group.Month,
        Expand = Expand.Providers,
    });
    // TODO: Handle 'response' of type IReadOnlyList<Rate>
}
catch (ApiException<GetRatesError> ex)
{
    if (ex.Error.TryGetNotFoundModel(out var error))
    {
        // TODO: Handle 'error' of type NotFoundModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GetRatesAsResult(new GetRatesRequest
{
    Date = DateTimeOffset.Parse("2024-01-15T00:00:00Z"),
    From = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
    To = DateTimeOffset.Parse("2024-01-31T00:00:00Z"),
    Base = "USD",
    Quotes = "USD,GBP,JPY",
    Providers = "ECB,TCMB",
    Group = Group.Month,
    Expand = Expand.Providers,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Rate>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNotFoundModel(out var payload))
    {
        // TODO: Handle 'payload' of type NotFoundModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRatesRequest](src/FrankfurterApi/Requests/GetRatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Rate](src/FrankfurterApi/Models/Rate.cs)&gt;</code>

**OnError**: <code>[ApiException](src/FrankfurterApi/Core/Exceptions/ApiException.cs)&lt;[GetRatesError](src/FrankfurterApi/Errors/GetRatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Rate&gt;, GetRatesError&gt;&gt; GetRatesAsResult(GetRatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

