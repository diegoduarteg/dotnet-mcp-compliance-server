# .NET Compliance MCP Reference Server

A reference Model Context Protocol (MCP) server demonstrating a guarded interface to a legacy corporate tax/compliance engine. The included anomaly data and rule calculations are illustrative only, not tax, legal, or accounting advice.

## Architecture highlights

- .NET 11 ASP.NET Core server using stateless MCP Streamable HTTP at `/mcp`.
- Deterministic C# decimal calculations for the supported `IRC-163J` and `IRC-274` demo rules.
- Remediation drafts always return `PENDING_HUMAN_REVIEW`; no tool commits a ledger mutation.
- Call-tool audit filtering masks EIN/TIN-shaped values before serialized arguments are logged.
- Read-only `compliance://policies/guardrails` resource describes the governance boundaries.

The demo `grossRevenue` calculation base is a simplification. Production IRC 163(j) calculations use adjusted taxable income and require validation against current law and authoritative source data.

## Quick start

From the repository root:

```powershell
dotnet run --project .\src\ComplianceMcpServer\ComplianceMcpServer.csproj --urls http://localhost:5000
```

Check `http://localhost:5000/health`. The MCP endpoint is `http://localhost:5000/mcp`.

## MCP Inspector

Start the server, then run MCP Inspector in another terminal:

```powershell
npx @modelcontextprotocol/inspector
```

Choose **Streamable HTTP** and enter `http://localhost:5000/mcp` to inspect the available tools and policy resource.

## VS Code Copilot Agent

1. Start the server on port 5000 using the command above.
2. Open this workspace in VS Code with GitHub Copilot Agent mode.
3. Use the server definition in the repository-root `.mcp.json`. If your MCP client does not load that file automatically, configure the same `http://localhost:5000/mcp` endpoint in the client's settings. VS Code workspace MCP configuration may need to be added locally under `.vscode/mcp.json`, which is gitignored.
4. Ask the agent to list the compliance tools, validate a supported deduction, or read `compliance://policies/guardrails`.
5. Confirm that remediation requests create drafts only and always require human review.

Do not submit real taxpayer identifiers or production filings to this demonstration server.

## Build and test

```powershell
dotnet build
dotnet test
```
