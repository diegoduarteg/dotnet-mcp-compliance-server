namespace ComplianceMcpServer.Services;

public sealed record FilingAnomaly(
    string EntityId,
    int TaxYear,
    string RuleCode,
    string Description,
    decimal ReportedAmount,
    decimal ExpectedMaximum,
    string MaskedEin);

public sealed record RuleValidationResult(
    string RuleCode,
    decimal ClaimedAmount,
    decimal StatutoryLimit,
    decimal AllowedAmount,
    decimal DisallowedAmount,
    bool IsCompliant);

public sealed record RemediationDraft(
    string TicketId,
    string EntityId,
    string RuleCode,
    decimal ProposedAdjustment,
    string Justification,
    string Status);

public interface ILegacyComplianceEngine
{
    IReadOnlyList<FilingAnomaly> GetAnomalies(string entityId, int taxYear);

    RuleValidationResult ValidateDeduction(string ruleCode, decimal claimedAmount, decimal grossRevenue);

    RemediationDraft CreatePendingRemediation(
        string entityId,
        string ruleCode,
        decimal proposedAdjustment,
        string justification);
}

public sealed class LegacyComplianceEngine : ILegacyComplianceEngine
{
    private const string MaskedEin = "XX-XXX4829";

    public IReadOnlyList<FilingAnomaly> GetAnomalies(string entityId, int taxYear)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(taxYear);

        return
        [
            new FilingAnomaly(
                entityId,
                taxYear,
                "IRC-163J",
                "Reported business interest expense exceeds the demo 30% of $400,000 adjusted taxable income limit.",
                420_000m,
                120_000m,
                MaskedEin),
            new FilingAnomaly(
                entityId,
                taxYear,
                "IRC-174",
                "Reported research amortization differs from the configured five-year demo schedule.",
                100_000m,
                60_000m,
                MaskedEin)
        ];
    }

    public RuleValidationResult ValidateDeduction(
        string ruleCode,
        decimal claimedAmount,
        decimal grossRevenue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleCode);
        ArgumentOutOfRangeException.ThrowIfNegative(claimedAmount);
        ArgumentOutOfRangeException.ThrowIfNegative(grossRevenue);

        var (normalizedRuleCode, rate) = ruleCode.Trim().ToUpperInvariant() switch
        {
            "IRC-163J" => ("IRC-163J", 0.30m),
            "IRC-274" => ("IRC-274", 0.50m),
            _ => throw new ArgumentException($"Unsupported deduction rule '{ruleCode}'.", nameof(ruleCode))
        };

        // grossRevenue is a simplified demo base; production IRC 163(j) uses adjusted taxable income.
        var statutoryLimit = decimal.Round(grossRevenue * rate, 2, MidpointRounding.AwayFromZero);
        var allowedAmount = Math.Min(claimedAmount, statutoryLimit);

        return new RuleValidationResult(
            normalizedRuleCode,
            claimedAmount,
            statutoryLimit,
            allowedAmount,
            claimedAmount - allowedAmount,
            claimedAmount <= statutoryLimit);
    }

    public RemediationDraft CreatePendingRemediation(
        string entityId,
        string ruleCode,
        decimal proposedAdjustment,
        string justification)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityId);
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleCode);
        ArgumentOutOfRangeException.ThrowIfNegative(proposedAdjustment);
        ArgumentException.ThrowIfNullOrWhiteSpace(justification);

        return new RemediationDraft(
            Guid.NewGuid().ToString("N"),
            entityId,
            ruleCode.Trim().ToUpperInvariant(),
            proposedAdjustment,
            justification.Trim(),
            "PENDING_HUMAN_REVIEW");
    }
}
