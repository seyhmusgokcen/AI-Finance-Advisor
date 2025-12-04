namespace FinanceAdvisor.Domain.Entities
{
    /// <summary>
    /// Represents a financial risk analysis for a user
    /// </summary>
    public class RiskAnalysis
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public RiskLevel OverallRiskLevel { get; set; }
        public decimal RiskScore { get; set; }
        public decimal SavingsRate { get; set; }
        public decimal DebtToIncomeRatio { get; set; }
        public decimal VolatilityScore { get; set; }
        public string Analysis { get; set; } = string.Empty;
        public DateTime AnalysisDate { get; set; }

        public virtual User User { get; set; } = null!;
    }
}