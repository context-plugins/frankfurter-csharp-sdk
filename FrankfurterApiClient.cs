using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FrankfurterApi.Core;
using FrankfurterApi.Core.ErrorResponse;
using FrankfurterApi.Core.Exceptions;
using FrankfurterApi.Core.Extensions;
using FrankfurterApi.Core.Logging;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Core.Request;
using FrankfurterApi.Core.Response;
using FrankfurterApi.Errors;
using FrankfurterApi.Models;
using FrankfurterApi.Models.Enums;

namespace FrankfurterApi;

/// <summary>
/// Frankfurter is an open-source API for current and historical foreign exchange rates published by central banks.
/// </summary>
public sealed class FrankfurterApiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    public FrankfurterApiClient(HttpClient httpClient, FrankfurterApiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory =
            new HeadersFactory([new HeaderParam("User-Agent", "FrankfurterApiClient/2.1.1 CSharp"),
                    new HeaderParam("X-APIMatic-Lang", "CSharp"),
                    new HeaderParam("X-APIMatic-Package-Version", "2.1.1"),
                    new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
                    new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
                    new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime)]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry);
        var httpLogger = new HttpLogger(options.Logging, "FrankfurterApiClient");
        _rawClient =
            new RawClient(httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks);
    }

    /// <summary>
    /// Get available currencies
    /// </summary>
    /// <param name="scope">Set to 'all' to include legacy currencies</param>
    /// <param name="providers">Comma-separated list of data providers to include</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Currency"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available currencies with their names and date ranges. By default, only active currencies are included.
    /// </remarks>
    public Task<IReadOnlyList<Currency>> GetCurrencies(Scope? scope,
        string? providers,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/currencies"),
            [],
            [new Param("scope", scope), new Param("providers", providers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Currency>>(),
            RawErrorResponse.Instance,
            [],
            requestOptions,
            ct);

    /// <summary>
    /// Get a single currency
    /// </summary>
    /// <param name="code"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CurrencyDetail"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetCurrencyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details for a single currency, including provider information or peg metadata.
    /// </remarks>
    public Task<CurrencyDetail> GetCurrency(string code,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/currency/{code}"),
            [new TemplateParam("code", code)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CurrencyDetail>(),
            GetCurrencyErrorResponse.Instance,
            [],
            requestOptions,
            ct);

    /// <summary>
    /// Get available data providers
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Provider"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available exchange rate data providers with their base currency.
    /// </remarks>
    public Task<IReadOnlyList<Provider>> GetProviders(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/providers"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Provider>>(),
            RawErrorResponse.Instance,
            [],
            requestOptions,
            ct);

    /// <summary>
    /// Get a single exchange rate pair
    /// </summary>
    /// <param name="base"></param>
    /// <param name="quote"></param>
    /// <param name="date">Specific date (YYYY-MM-DD). Cannot be combined with from/to.</param>
    /// <param name="providers">Comma-separated list of data providers to include</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Rate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetRateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the blended exchange rate for a single currency pair. Without a date param, returns the latest rate. A same-currency pair returns the identity rate of 1.
    /// </remarks>
    public Task<Rate> GetRate(string @base,
        string quote,
        DateTimeOffset? date,
        string? providers,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/rate/{base}/{quote}"),
            [new TemplateParam("base", @base), new TemplateParam("quote", quote)],
            [new Param("date", date?.ToDate()), new Param("providers", providers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Rate>(),
            GetRateErrorResponse.Instance,
            [],
            requestOptions,
            ct);

    /// <summary>
    /// Get exchange rates
    /// </summary>
    /// <param name="date">Specific date (YYYY-MM-DD). Cannot be combined with from/to.</param>
    /// <param name="from">Start of date range (YYYY-MM-DD)</param>
    /// <param name="to">End of date range (YYYY-MM-DD). Defaults to today.</param>
    /// <param name="quotes">Comma-separated list of quote currencies to include</param>
    /// <param name="providers">Comma-separated list of data providers to include</param>
    /// <param name="group">Downsample rates by time period. Only applies to date ranges.</param>
    /// <param name="expand">Comma-separated list of optional fields to include per record. Currently supports <c>providers</c>, which adds an array of <c>{ key, date, rate }</c> objects per record showing each provider's individual observation date and rate. Outliers excluded from the blend (and providers whose rate was overridden by a currency peg) are flagged with <c>excluded: true</c>. The field is omitted on synthesized peg rows where no provider published the quote. In CSV output, the <c>providers</c> column is encoded as <c>KEY:RATE</c> pairs joined by <c>|</c>, with a trailing <c>*</c> on excluded entries (e.g. <c>ECB:0.92|FED:1.50*</c>).</param>
    /// <param name="base">Base currency (default: EUR)</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Rate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetRatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns exchange rates blended across providers. Without date params, returns the latest rates. Each record is a single currency pair. The response includes an identity record for the base currency (base equals quote, rate 1), subject to the quotes filter like any other record. Daily date ranges of any length are served, including full history. Limit: requests using <c>providers</c> or <c>expand=providers</c> recompute the blend per date, so at daily granularity they return 422 for ranges longer than 5 years. With <c>providers</c> naming at most 5 providers, a <c>quotes</c> list of at most 5 currencies lifts the cap; without <c>providers</c>, <c>expand=providers</c> ranges compute every currency regardless of <c>quotes</c>, so aggregate with <c>group=week</c> or <c>group=month</c>, add <c>providers</c>, or split the range into shorter requests.
    /// </remarks>
    public Task<IReadOnlyList<Rate>> GetRates(DateTimeOffset? date,
        DateTimeOffset? from,
        DateTimeOffset? to,
        string? quotes,
        string? providers,
        Group? group,
        Expand? expand,
        string? @base = "EUR",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/rates"),
            [],
            [new Param("date", date?.ToDate()),
                new Param("from", from?.ToDate()),
                new Param("to", to?.ToDate()),
                new Param("base", @base),
                new Param("quotes", quotes),
                new Param("providers", providers),
                new Param("group", group),
                new Param("expand", expand)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Rate>>(),
            GetRatesErrorResponse.Instance,
            [],
            requestOptions,
            ct);
}
