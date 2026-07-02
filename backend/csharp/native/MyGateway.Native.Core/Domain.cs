namespace MyGateway.Native.Core;

public sealed record RouteDefinition(string Id, string PathPrefix, string ServiceId, TimeSpan Timeout);

public sealed record ServiceDefinition(string Id, IReadOnlyList<string> Instances);

public interface IRouteProvider
{
    RouteDefinition? MatchRoute(string path);
    IReadOnlyList<RouteDefinition> GetRoutes();
}

public interface IServiceDiscovery
{
    ServiceDefinition? GetService(string serviceId);
    IReadOnlyList<ServiceDefinition> GetServices();
}

public interface ILoadBalancer
{
    string? SelectInstance(ServiceDefinition service);
}
