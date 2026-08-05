# Reference

> Source: [FrankfurterApiClient](FrankfurterApiClient.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Currency&gt;&gt; GetCurrencies(Scope? scope, string? providers, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.GetCurrencies(scope, providers);
    // TODO: Handle 'response' of type IReadOnlyList<Currency>
}
catch (SdkException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>scope</code> | <code>[Scope?](Models/Enums/Scope.cs)</code> | Set to 'all' to include legacy currencies |
| <code>providers</code> | <code>string?</code> | Comma-separated list of data providers to include |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Currency](Models/Currency.cs)&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RawError](Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CurrencyDetail&gt; GetCurrency(string code, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.GetCurrency(code);
    // TODO: Handle 'response' of type CurrencyDetail
}
catch (SdkException<GetCurrencyError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetCurrencyError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>code</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CurrencyDetail](Models/CurrencyDetail.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetCurrencyError](Errors/GetCurrencyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Provider&gt;&gt; GetProviders(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
catch (SdkException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Provider](Models/Provider.cs)&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RawError](Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Rate&gt; GetRate(string @base, string quote, DateTimeOffset? date, string? providers, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.GetRate(@base, quote, date, providers);
    // TODO: Handle 'response' of type Rate
}
catch (SdkException<GetRateError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetRateError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>@base</code> | <code>string</code> | - |
| <code>quote</code> | <code>string</code> | - |
| <code>date</code> | <code>DateTimeOffset?</code> | Specific date (YYYY-MM-DD). Cannot be combined with from/to. |
| <code>providers</code> | <code>string?</code> | Comma-separated list of data providers to include |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Rate](Models/Rate.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetRateError](Errors/GetRateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Rate&gt;&gt; GetRates(DateTimeOffset? date, DateTimeOffset? from, DateTimeOffset? to, string? quotes, string? providers, Group? group, Expand? expand, string? @base = "EUR", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.GetRates(date, from, to, quotes, providers, group, expand);
    // TODO: Handle 'response' of type IReadOnlyList<Rate>
}
catch (SdkException<GetRatesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetRatesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>date</code> | <code>DateTimeOffset?</code> | Specific date (YYYY-MM-DD). Cannot be combined with from/to. |
| <code>from</code> | <code>DateTimeOffset?</code> | Start of date range (YYYY-MM-DD) |
| <code>to</code> | <code>DateTimeOffset?</code> | End of date range (YYYY-MM-DD). Defaults to today. |
| <code>quotes</code> | <code>string?</code> | Comma-separated list of quote currencies to include |
| <code>providers</code> | <code>string?</code> | Comma-separated list of data providers to include |
| <code>group</code> | <code>[Group?](Models/Enums/Group.cs)</code> | Downsample rates by time period. Only applies to date ranges. |
| <code>expand</code> | <code>[Expand?](Models/Enums/Expand.cs)</code> | Comma-separated list of optional fields to include per record. Currently supports `providers`, which adds an array of `{ key, date, rate }` objects per record showing each provider's individual observation date and rate. Outliers excluded from the blend (and providers whose rate was overridden by a currency peg) are flagged with `excluded: true`. The field is omitted on synthesized peg rows where no provider published the quote. In CSV output, the `providers` column is encoded as `KEY:RATE` pairs joined by `\|`, with a trailing `*` on excluded entries (e.g. `ECB:0.92\|FED:1.50*`). |
| <code>@base</code> | <code>string?</code> | Base currency (default: EUR)<br>**Default**: "EUR" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Rate](Models/Rate.cs)&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetRatesError](Errors/GetRatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

