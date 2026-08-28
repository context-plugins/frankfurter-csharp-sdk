using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Frankfurter.Core.Hooks;

namespace Frankfurter.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
