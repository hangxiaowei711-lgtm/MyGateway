using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Http;
using MyGateway.Native.Core;

namespace MyGateway.Native.Infrastructure;

public sealed class HttpClientProxyEngine(HttpClient httpClient, ILogger<HttpClientProxyEngine> logger)
{
    private static readonly HashSet<string> HopByHopHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Connection", "Keep-Alive", "Proxy-Authenticate", "Proxy-Authorization",
        "TE", "Trailer", "Transfer-Encoding", "Upgrade"
    };

    public async Task ProxyAsync(HttpContext context, RouteDefinition route, string instance)
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
            timeout.CancelAfter(route.Timeout);

            using var upstreamRequest = CreateRequest(context.Request, instance);
            using var upstreamResponse = await httpClient.SendAsync(
                upstreamRequest, HttpCompletionOption.ResponseHeadersRead, timeout.Token);

            await CopyResponseAsync(context.Response, upstreamResponse, timeout.Token);
            Log(context, route, instance, context.Response.StatusCode);
        }
        catch (OperationCanceledException) when (!context.RequestAborted.IsCancellationRequested)
        {
            context.Response.StatusCode = 504;
            Log(context, route, instance, 504);
        }
        catch (HttpRequestException)
        {
            context.Response.StatusCode = 502;
            Log(context, route, instance, 502);
        }
    }

    private static HttpRequestMessage CreateRequest(HttpRequest request, string instance)
    {
        var upstream = new Uri(instance);
        var target = new UriBuilder(upstream)
        {
            Path = $"{upstream.AbsolutePath.TrimEnd('/')}{request.Path.Value}",
            Query = request.QueryString.HasValue ? request.QueryString.Value![1..] : string.Empty
        }.Uri;

        var msg = new HttpRequestMessage(new HttpMethod(request.Method), target);
        if (request.ContentLength > 0 || request.Headers.ContainsKey("Content-Type"))
        {
            msg.Content = new StreamContent(request.Body);
        }

        foreach (var header in request.Headers)
        {
            if (HopByHopHeaders.Contains(header.Key) || header.Key == "Host") continue;
            if (!msg.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray()))
            {
                msg.Content?.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
            }
        }
        return msg;
    }

    private static async Task CopyResponseAsync(HttpResponse response, HttpResponseMessage upstreamResponse, CancellationToken token)
    {
        response.StatusCode = (int)upstreamResponse.StatusCode;
        foreach (var header in upstreamResponse.Headers.Concat(upstreamResponse.Content.Headers))
        {
            if (!HopByHopHeaders.Contains(header.Key))
            {
                response.Headers[header.Key] = new StringValues(header.Value.ToArray());
            }
        }
        response.Headers.Remove("transfer-encoding");
        await upstreamResponse.Content.CopyToAsync(response.Body, token);
    }

    private void Log(HttpContext ctx, RouteDefinition r, string inst, int status) =>
        logger.LogInformation("Proxy {Method} {Path} -> {Service} {Instance} [{Status}]",
            ctx.Request.Method, ctx.Request.Path, r.ServiceId, inst, status);
}
