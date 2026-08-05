using FrankfurterApi.Core.Configuration;
using FrankfurterApi.Servers;

namespace FrankfurterApi;

public class FrankfurterApiClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
}
