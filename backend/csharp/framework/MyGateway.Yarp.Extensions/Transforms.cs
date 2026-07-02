using Microsoft.Extensions.DependencyInjection;
using Microsoft.ReverseProxy.Configuration;

namespace MyGateway.Yarp.Extensions;

public static class GatewayBuilderExtensions
{
    public static IReverseProxyBuilder AddGatewayTransforms(this IReverseProxyBuilder builder)
    {
        // Add custom transform providers here
        // builder.AddTransforms(context => { ... });
        return builder;
    }
}
