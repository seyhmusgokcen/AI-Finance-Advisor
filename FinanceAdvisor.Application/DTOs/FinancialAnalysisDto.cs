namespace FinanceAdvisor.Application.DTOs
{
    /// <summary>
    /// Data transfer object for comprehensive financial analysis
    /// </summary>
    public class FinancialAnalysisDto
    {
        public Guid UserId { get; set; }
        public DateTime AnalysisDate { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetSavings { get; set; }
        public decimal SavingsRate { get; set; }
        public Dictionary<string, decimal> SpendingByCategory { get; set; } = new();
        public RiskAnalysisDto RiskAnalysis { get; set; } = new();
        public List<BudgetRecommendationDto> BudgetRecommendations { get; set; } = new();
        public List<FinancialRecommendationDto> Recommendations { get; set; } = new();
        public SpendingForecastDto SpendingForecast { get; set; } = new();
    }
}