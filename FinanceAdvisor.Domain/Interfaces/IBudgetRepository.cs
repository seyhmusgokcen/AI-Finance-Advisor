namespace FinanceAdvisor.Domain.Interfaces
{
    using FinanceAdvisor.Domain.Entities;

    /// <summary>
    /// Repository interface for budget-specific operations
    /// </summary>
    public interface IBudgetRepository : IRepository<Budget>
    {
        Task<IEnumerable<Budget>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Budget?> GetByCategoryAsync(Guid userId, string category, DateTime periodStart, CancellationToken cancellationToken = default);
        Task<IEnumerable<Budget>> GetExceededBudgetsAsync(Guid userId, CancellationToken cancellationToken = default);
        Task UpdateSpentAmountAsync(Guid budgetId, decimal amount, CancellationToken cancellationToken = default);
    }
}