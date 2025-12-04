namespace FinanceAdvisor.Domain.Entities
{
    /// <summary>
    /// Represents a budget allocation for a specific category
    /// </summary>
    public class Budget
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal AllocatedAmount { get; set; }
        public decimal SpentAmount { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public BudgetStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual User User { get; set; } = null!;

        public decimal RemainingAmount => AllocatedAmount - SpentAmount;
        public decimal UtilizationPercentage => AllocatedAmount > 0 ? (SpentAmount / AllocatedAmount) * 100 : 0;
    }
}