using ComplianceMcpServer.Filters;
using ComplianceMcpServer.Services;
using ComplianceMcpServer.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ILegacyComplianceEngine, LegacyComplianceEngine>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<ComplianceTools>()
    .WithResources<ComplianceResources>()
    .WithRequestFilters(filters => filters.AddCallToolFilter(SocAuditFilter.Create()));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapMcp("/mcp");

app.Run();
