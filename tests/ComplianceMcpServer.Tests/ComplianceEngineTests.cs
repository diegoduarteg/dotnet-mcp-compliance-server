using ComplianceMcpServer.Filters;
using ComplianceMcpServer.Services;
using Xunit;

namespace ComplianceMcpServer.Tests;

public sealed class ComplianceEngineTests
{
    private readonly LegacyComplianceEngine _engine = new();

    [Theory]
    [InlineData("IRC-163J", 400, 1000, 300, 300, 100)]
    [InlineData("IRC-274", 600, 1000, 500, 500, 100)]
    public void ValidateDeduction_AppliesDeterministicRuleLimit(
        string ruleCode,
        decimal claimedAmount,
        decimal grossRevenue,
        decimal expectedLimit,
        decimal expectedAllowed,
        decimal expectedDisallowed)
    {
        var first = _engine.ValidateDeduction(ruleCode, claimedAmount, grossRevenue);
        var second = _engine.ValidateDeduction(ruleCode, claimedAmount, grossRevenue);

        Assert.Equal(expectedLimit, first.StatutoryLimit);
        Assert.Equal(expectedAllowed, first.AllowedAmount);
        Assert.Equal(expectedDisallowed, first.DisallowedAmount);
        Assert.Equal(first, second);
    }

    [Fact]
    public void CreatePendingRemediation_AlwaysRequiresHumanReview()
    {
        var draft = _engine.CreatePendingRemediation("entity-123", "irc-163j", 100m, "Reconcile expense support.");

        Assert.Equal("PENDING_HUMAN_REVIEW", draft.Status);
        Assert.Equal("IRC-163J", draft.RuleCode);
    }

    [Fact]
    public void GetAnomalies_Irc163jUsesAtiLimitAndDiscrepancy()
    {
        var anomaly = Assert.Single(
            _engine.GetAnomalies("entity-123", 2025),
            item => item.RuleCode == "IRC-163J");

        Assert.Equal(420_000m, anomaly.ReportedAmount);
        Assert.Equal(120_000m, anomaly.ExpectedMaximum);
        Assert.Equal(300_000m, anomaly.ReportedAmount - anomaly.ExpectedMaximum);
    }

    [Fact]
    public void RedactSensitiveData_ReplacesEinInSerializedArguments()
    {
        var redacted = SocAuditFilter.RedactSensitiveData("""{"ein":"12-3456789","note":"not an id"}""");

        Assert.Equal("""{"ein":"XX-XXXXXXX","note":"not an id"}""", redacted);
    }
}
