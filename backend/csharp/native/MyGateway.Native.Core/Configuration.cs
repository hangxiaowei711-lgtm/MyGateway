namespace MyGateway.Native.Core;

public sealed record GatewayConfig
{
    public ServerConfig Server { get; init; } = new();
    public List<RouteConfig> Routes { get; init; } = [];
    public List<ServiceConfig> Services { get; init; } = [];
}

public sealed record ServerConfig
{
    public string Host { get; init; } = "127.0.0.1";
    public int Port { get; init; } = 8080;
}

public sealed record RouteConfig
{
    public string Id { get; init; } = string.Empty;
    public string PathPrefix { get; init; } = string.Empty;
    public string ServiceId { get; init; } = string.Empty;
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(3);
}

public sealed record ServiceConfig
{
    public string Id { get; init; } = string.Empty;
    public List<string> Instances { get; init; } = [];
}
