using Microsoft.Extensions.Options;
using MyGateway.Native.Core;

namespace MyGateway.Native.Infrastructure;

public sealed class StaticServiceDiscovery(IOptionsMonitor<GatewayConfig> options) : IServiceDiscovery
{
    public ServiceDefinition? GetService(string serviceId)
    {
        return options.CurrentValue.Services
            .Where(s => string.Equals(s.Id, serviceId, StringComparison.OrdinalIgnoreCase))
            .Select(s => new ServiceDefinition(s.Id, s.Instances))
            .FirstOrDefault();
    }

    public IReadOnlyList<ServiceDefinition> GetServices()
    {
        return options.CurrentValue.Services
            .Select(s => new ServiceDefinition(s.Id, s.Instances))
            .ToArray();
    }
}
