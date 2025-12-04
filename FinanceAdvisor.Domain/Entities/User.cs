namespace FinanceAdvisor.Domain.Entities
{
    /// <summary>
    /// Represents a user of the financial advisor system
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public decimal MonthlyIncome { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();
        public virtual ICollection<FinancialRecommendation> Recommendations { get; set; } = new List<FinancialRecommendation>();
    }
}