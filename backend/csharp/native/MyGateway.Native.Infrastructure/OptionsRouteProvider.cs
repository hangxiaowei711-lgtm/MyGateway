using Microsoft.Extensions.Options;
using MyGateway.Native.Core;

namespace MyGateway.Native.Infrastructure;

public sealed class OptionsRouteProvider(IOptionsMonitor<GatewayConfig> options) : IRouteProvider
{
    public RouteDefinition? MatchRoute(string path)
    {
        return options.CurrentValue.Routes
            .OrderByDescending(r => r.PathPrefix.Length)
            .Where(r => path.StartsWith(r.PathPrefix, StringComparison.OrdinalIgnoreCase))
            .Select(r => new RouteDefinition(r.Id, r.PathPrefix, r.ServiceId, r.Timeout))
            .FirstOrDefault();
    }

    public IReadOnlyList<RouteDefinition> GetRoutes()
    {
        return options.CurrentValue.Routes
            .Select(r => new RouteDefinition(r.Id, r.PathPrefix, r.ServiceId, r.Timeout))
            .ToArray();
    }
}
