using System.Collections.Concurrent;
using MyGateway.Native.Core;

namespace MyGateway.Native.Infrastructure;

public sealed class RoundRobinLoadBalancer : ILoadBalancer
{
    private readonly ConcurrentDictionary<string, int> _indexes = new(StringComparer.OrdinalIgnoreCase);

    public string? SelectInstance(ServiceDefinition service)
    {
        if (service.Instances.Count == 0)
        {
            return null;
        }

        var index = _indexes.AddOrUpdate(
            service.Id,
            0,
            (_, current) => (current + 1) % service.Instances.Count);

        return service.Instances[index];
    }
}
