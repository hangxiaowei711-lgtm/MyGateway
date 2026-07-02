using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MyGateway.Native.Core;
using MyGateway.Native.Infrastructure;

namespace MyGateway.Native.Host;

public static class GatewayEndpoints
{
    public static IEndpointRouteBuilder MapGateway(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", () => Results.Ok(new { status = "ok" }));
        
        endpoints.MapGet("/routes", (IRouteProvider routeProvider) => 
            Results.Ok(routeProvider.GetRoutes()));
            
        endpoints.MapGet("/services", (IServiceDiscovery discovery) => 
            Results.Ok(discovery.GetServices()));

        var methods = new[] { "GET", "POST", "PUT", "DELETE", "PATCH", "HEAD", "OPTIONS" };
        endpoints.MapMethods("/{**catch-all}", methods, HandleRequestAsync);

        return endpoints;
    }

    private static async Task HandleRequestAsync(
        HttpContext context, 
        IRouteProvider routeProvider,
        IServiceDiscovery discovery,
        ILoadBalancer loadBalancer,
        HttpClientProxyEngine proxy)
    {
        var route = routeProvider.MatchRoute(context.Request.Path);
        if (route is null)
        {
            context.Response.StatusCode = 404;
            return;
        }

        var service = discovery.GetService(route.ServiceId);
        if (service is null)
        {
            context.Response.StatusCode = 503;
            return;
        }

        var instance = loadBalancer.SelectInstance(service);
        if (instance is null)
        {
            context.Response.StatusCode = 503;
            return;
        }

        await proxy.ProxyAsync(context, route, instance);
    }
}
