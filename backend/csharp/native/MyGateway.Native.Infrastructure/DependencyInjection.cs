using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MyGateway.Native.Core;

namespace MyGateway.Native.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNativeGateway(this IServiceCollection services, Action<GatewayConfig> configure)
    {
        services.Configure(configure);
        
        services.AddSingleton<IRouteProvider, OptionsRouteProvider>();
        services.AddSingleton<IServiceDiscovery, StaticServiceDiscovery>();
        services.AddSingleton<ILoadBalancer, RoundRobinLoadBalancer>();
        
        services.AddHttpClient<HttpClientProxyEngine>();

        return services;
    }
}
