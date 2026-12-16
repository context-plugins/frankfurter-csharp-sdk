using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FrankfurterApi.Core;
using FrankfurterApi.Core.Authentication;
using FrankfurterApi.Core.Configuration;
using FrankfurterApi.Core.ErrorResponse;
using FrankfurterApi.Core.Exceptions;
using FrankfurterApi.Core.Extensions;
using FrankfurterApi.Core.Logging;
using FrankfurterApi.Core.Models;
using FrankfurterApi.Core.Request;
using FrankfurterApi.Core.Response;
using FrankfurterApi.Errors;
using FrankfurterApi.Models;
using FrankfurterApi.Requests;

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
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "FrankfurterApiClient/2.1.1 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2.1.1"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("FRANKFURTER_API_LOG"),
            "FrankfurterApiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
    }

    /// <summary>
    /// Get available currencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Currency"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available currencies with their names and date ranges. By default, only active currencies are included.
    /// </remarks>
    public Task<IReadOnlyList<Currency>> GetCurrencies(GetCurrenciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/currencies"),
            [],
            [new Param("scope", request.Scope), new Param("providers", request.Providers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Currency>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get available currencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Currency"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns available currencies with their names and date ranges. By default, only active currencies are included.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Currency>, RawError>> GetCurrenciesAsResult(GetCurrenciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/currencies"),
            [],
            [new Param("scope", request.Scope), new Param("providers", request.Providers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Currency>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a single currency
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CurrencyDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCurrencyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details for a single currency, including provider information or peg metadata.
    /// </remarks>
    public Task<CurrencyDetail> GetCurrency(GetCurrencyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/currency/{code}"),
            [new TemplateParam("code", request.Code)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CurrencyDetail>(),
            GetCurrencyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a single currency
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CurrencyDetail"/> of <see cref="GetCurrencyError"/> instance.</returns>
    /// <remarks>
    /// Returns details for a single currency, including provider information or peg metadata.
    /// </remarks>
    public Task<ApiResult<CurrencyDetail, GetCurrencyError>> GetCurrencyAsResult(GetCurrencyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/currency/{code}"),
            [new TemplateParam("code", request.Code)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CurrencyDetail>(),
            GetCurrencyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get available data providers
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Provider"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available exchange rate data providers with their base currency.
    /// </remarks>
    public Task<IReadOnlyList<Provider>> GetProviders(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/providers"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Provider>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get available data providers
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Provider"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns available exchange rate data providers with their base currency.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Provider>, RawError>> GetProvidersAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/providers"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Provider>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a single exchange rate pair
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Rate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the blended exchange rate for a single currency pair. Without a date param, returns the latest rate. A same-currency pair returns the identity rate of 1.
    /// </remarks>
    public Task<Rate> GetRate(GetRateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rate/{base}/{quote}"),
            [new TemplateParam("base", request.Base), new TemplateParam("quote", request.Quote)],
            [new Param("date", request.Date?.ToDate()), new Param("providers", request.Providers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Rate>(),
            GetRateError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a single exchange rate pair
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Rate"/> of <see cref="GetRateError"/> instance.</returns>
    /// <remarks>
    /// Returns the blended exchange rate for a single currency pair. Without a date param, returns the latest rate. A same-currency pair returns the identity rate of 1.
    /// </remarks>
    public Task<ApiResult<Rate, GetRateError>> GetRateAsResult(GetRateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rate/{base}/{quote}"),
            [new TemplateParam("base", request.Base), new TemplateParam("quote", request.Quote)],
            [new Param("date", request.Date?.ToDate()), new Param("providers", request.Providers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Rate>(),
            GetRateError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get exchange rates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Rate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns exchange rates blended across providers. Without date params, returns the latest rates. Each record is a single currency pair. The response includes an identity record for the base currency (base equals quote, rate 1), subject to the quotes filter like any other record. Daily date ranges of any length are served, including full history. Limit: requests using <c>providers</c> or <c>expand=providers</c> recompute the blend per date, so at daily granularity they return 422 for ranges longer than 5 years. With <c>providers</c> naming at most 5 providers, a <c>quotes</c> list of at most 5 currencies lifts the cap; without <c>providers</c>, <c>expand=providers</c> ranges compute every currency regardless of <c>quotes</c>, so aggregate with <c>group=week</c> or <c>group=month</c>, add <c>providers</c>, or split the range into shorter requests.
    /// </remarks>
    public Task<IReadOnlyList<Rate>> GetRates(GetRatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rates"),
            [],
            [
                new Param("date", request.Date?.ToDate()),
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("base", request.Base),
                new Param("quotes", request.Quotes),
                new Param("providers", request.Providers),
                new Param("group", request.Group),
                new Param("expand", request.Expand),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Rate>>(),
            GetRatesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get exchange rates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Rate"/> of <see cref="GetRatesError"/> instance.</returns>
    /// <remarks>
    /// Returns exchange rates blended across providers. Without date params, returns the latest rates. Each record is a single currency pair. The response includes an identity record for the base currency (base equals quote, rate 1), subject to the quotes filter like any other record. Daily date ranges of any length are served, including full history. Limit: requests using <c>providers</c> or <c>expand=providers</c> recompute the blend per date, so at daily granularity they return 422 for ranges longer than 5 years. With <c>providers</c> naming at most 5 providers, a <c>quotes</c> list of at most 5 currencies lifts the cap; without <c>providers</c>, <c>expand=providers</c> ranges compute every currency regardless of <c>quotes</c>, so aggregate with <c>group=week</c> or <c>group=month</c>, add <c>providers</c>, or split the range into shorter requests.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Rate>, GetRatesError>> GetRatesAsResult(GetRatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rates"),
            [],
            [
                new Param("date", request.Date?.ToDate()),
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("base", request.Base),
                new Param("quotes", request.Quotes),
                new Param("providers", request.Providers),
                new Param("group", request.Group),
                new Param("expand", request.Expand),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Rate>>(),
            GetRatesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
