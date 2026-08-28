using System.Collections.Generic;
using Frankfurter.Core.Configuration;
using Frankfurter.Core.Hooks;
using Frankfurter.Servers;

namespace Frankfurter;

public class FrankfurterClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
}
