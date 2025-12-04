namespace FinanceAdvisor.Application.DTOs
{
    /// <summary>
    /// Data transfer object for budgets
    /// </summary>
    public class BudgetDto
    {
        public Guid Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal AllocatedAmount { get; set; }
        public decimal SpentAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public decimal UtilizationPercentage { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
    }

    public class CreateBudgetDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal AllocatedAmount { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
    }
}