using System.Net.Http;

namespace FrankfurterApi.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
