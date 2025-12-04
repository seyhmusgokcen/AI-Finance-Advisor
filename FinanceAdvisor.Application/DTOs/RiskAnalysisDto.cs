namespace FinanceAdvisor.Application.DTOs
{
    public class RiskAnalysisDto
    {
        public string RiskLevel { get; set; } = string.Empty;
        public decimal RiskScore { get; set; }
        public decimal SavingsRate { get; set; }
        public decimal VolatilityScore { get; set; }
        public string Analysis { get; set; } = string.Empty;
        public List<string> RiskFactors { get; set; } = new();
    }
}