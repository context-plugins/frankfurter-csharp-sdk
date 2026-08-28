using System.Net.Http;

namespace Frankfurter.Core.Request;

internal interface IRequest
{
    HttpContent Get();

    bool CanRetry { get; }
}