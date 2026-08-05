using Microsoft.Extensions.Logging;

namespace FrankfurterApi.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
