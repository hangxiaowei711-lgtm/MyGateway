using Microsoft.ReverseProxy.Configuration;
using MyGateway.Yarp.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddGatewayTransforms();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/routes", (IConfiguration configuration) =>
{
    var routes = configuration
        .GetSection("ReverseProxy:Routes")
        .GetChildren()
        .Select(route => new
        {
            RouteId = route.Key,
            ClusterId = route["ClusterId"],
            Path = route["Match:Path"]
        });

    return Results.Ok(routes);
});

app.MapGet("/services", (IConfiguration configuration) =>
{
    var services = configuration
        .GetSection("ReverseProxy:Clusters")
        .GetChildren()
        .Select(cluster => new
        {
            ClusterId = cluster.Key,
            LoadBalancingPolicy = cluster["LoadBalancingPolicy"],
            Instances = cluster.GetSection("Destinations").GetChildren()
                .Select(destination => destination["Address"])
                .ToArray()
        });

    return Results.Ok(services);
});

app.MapReverseProxy();

app.Run();
