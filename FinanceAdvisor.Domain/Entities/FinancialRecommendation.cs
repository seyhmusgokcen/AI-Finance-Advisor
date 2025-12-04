namespace FinanceAdvisor.Domain.Entities
{
    /// <summary>
    /// Represents an AI-generated financial recommendation
    /// </summary>
    public class FinancialRecommendation
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RecommendationType Type { get; set; }
        public PriorityLevel Priority { get; set; }
        public decimal? PotentialSavings { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }

        public virtual User User { get; set; } = null!;
    }
}