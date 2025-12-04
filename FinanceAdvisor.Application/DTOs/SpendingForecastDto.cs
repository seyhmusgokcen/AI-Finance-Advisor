namespace FinanceAdvisor.Application.DTOs
{
    public class SpendingForecastDto
    {
        public decimal PredictedMonthlySpending { get; set; }
        public decimal ConfidenceLevel { get; set; }
        public Dictionary<string, decimal> CategoryForecasts { get; set; } = new();
    }
}