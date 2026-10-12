using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using FrankfurterApi.Core.Hooks;

namespace FrankfurterApi.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
