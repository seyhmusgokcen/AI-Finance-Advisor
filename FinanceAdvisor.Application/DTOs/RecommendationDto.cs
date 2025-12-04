namespace FinanceAdvisor.Application.DTOs
{
    /// <summary>
    /// Data transfer object for financial recommendations
    /// </summary>
    public class FinancialRecommendationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public decimal? PotentialSavings { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BudgetRecommendationDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal RecommendedAmount { get; set; }
        public decimal CurrentSpending { get; set; }
        public string Reasoning { get; set; } = string.Empty;
    }
}