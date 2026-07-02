using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using MyGateway.Native.Core;
using MyGateway.Native.Infrastructure;
using MyGateway.Native.Host;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNativeGateway(options => 
    builder.Configuration.GetSection("Gateway").Bind(options));

var app = builder.Build();

app.MapGateway();

app.Run();
