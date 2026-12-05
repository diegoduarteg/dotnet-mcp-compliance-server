using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace ComplianceMcpServer.Filters;

public static partial class SocAuditFilter
{
    [GeneratedRegex(@"\b\d{2}-\d{7}\b")]
    private static partial Regex EinPattern();

    public static string RedactSensitiveData(string serializedArguments) =>
        EinPattern().Replace(serializedArguments, "XX-XXXXXXX");

    public static McpRequestFilter<CallToolRequestParams, CallToolResult> Create() =>
        next => (request, cancellationToken) => AuditAsync(next, request, cancellationToken);

    private static async ValueTask<CallToolResult> AuditAsync(
        McpRequestHandler<CallToolRequestParams, CallToolResult> next,
        RequestContext<CallToolRequestParams> request,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");
        var parameters = request.Params ?? throw new InvalidOperationException("MCP tool request parameters are missing.");
        var caller = request.User?.Identity?.Name ?? "anonymous";
        var serializedArguments = parameters.Arguments is null
            ? "{}"
            : JsonSerializer.Serialize(parameters.Arguments);
        var redactedArguments = RedactSensitiveData(serializedArguments);
        var services = request.Services ?? throw new InvalidOperationException("MCP request services are unavailable.");
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("SOC-AUDIT");

        var isError = false;
        try
        {
            var result = await next(request, cancellationToken).ConfigureAwait(false);
            isError = result.IsError ?? false;
            return result;
        }
        catch
        {
            isError = true;
            throw;
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation(
                "[SOC-AUDIT] {CorrelationId} {Caller} {ToolName} {IsError} {LatencyMilliseconds}ms {Arguments}",
                correlationId,
                caller,
                parameters.Name,
                isError,
                stopwatch.Elapsed.TotalMilliseconds,
                redactedArguments);
        }
    }
}
