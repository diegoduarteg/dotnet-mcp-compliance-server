using System.ComponentModel;
using ComplianceMcpServer.Services;
using ModelContextProtocol.Server;

namespace ComplianceMcpServer.Tools;

[McpServerToolType]
public sealed class ComplianceTools(ILegacyComplianceEngine engine)
{
    [McpServerTool(Name = "get_filing_anomalies")]
    [Description("Returns deterministic, masked mock filing anomalies for an entity and tax year.")]
    public IReadOnlyList<FilingAnomaly> GetFilingAnomalies(
        [Description("Opaque entity identifier; do not provide an EIN or other direct identifier.")] string entityId,
        [Description("Four-digit tax year for the mock filing.")] int taxYear) =>
        engine.GetAnomalies(entityId, taxYear);

    [McpServerTool(Name = "validate_deduction_rule")]
    [Description("Applies deterministic server-side statutory-limit arithmetic; the model must not estimate tax calculations.")]
    public RuleValidationResult ValidateDeductionRule(
        [Description("Supported rules: IRC-163J or IRC-274.")] string ruleCode,
        [Description("Deduction amount claimed in dollars.")] decimal claimedAmount,
        [Description("Demo calculation base in dollars.")] decimal grossRevenue) =>
        engine.ValidateDeduction(ruleCode, claimedAmount, grossRevenue);

    [McpServerTool(Name = "draft_remediation_adjustment")]
    [Description("Creates a pending remediation draft for human review; it never changes a ledger or commits a filing.")]
    public RemediationDraft DraftRemediationAdjustment(
        [Description("Opaque entity identifier; do not provide an EIN or other direct identifier.")] string entityId,
        [Description("Rule code requiring a proposed adjustment.")] string ruleCode,
        [Description("Proposed adjustment in dollars.")] decimal proposedAdjustment,
        [Description("Business justification for the human reviewer.")] string justification) =>
        engine.CreatePendingRemediation(entityId, ruleCode, proposedAdjustment, justification);
}

[McpServerResourceType]
public sealed class ComplianceResources
{
    [McpServerResource(UriTemplate = "compliance://policies/guardrails")]
    [Description("Read-only governance policy for deterministic calculations, remediation approvals, and PII minimization.")]
    public static string GetGuardrails() => """
        Compliance MCP guardrails:
        - Statutory calculations are performed by deterministic server-side rules, never estimated by an AI agent.
        - Remediation tools create drafts in PENDING_HUMAN_REVIEW only; a qualified human must approve changes outside this MCP server.
        - Use opaque entity identifiers. Do not send EINs, TINs, or other direct identifiers; audit logging masks EIN/TIN patterns.
        - Returned anomaly data is deterministic demonstration data and is not tax, legal, or accounting advice.
        """;
}
