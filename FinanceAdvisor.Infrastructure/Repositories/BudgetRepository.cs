namespace FinanceAdvisor.Infrastructure.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Infrastructure.Data;

    /// <summary>
    /// Repository for budget-specific operations
    /// </summary>
    public class BudgetRepository : Repository<Budget>, IBudgetRepository
    {
        public BudgetRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Budget>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Where(b => b.UserId == userId
                    && b.PeriodStart <= now
                    && b.PeriodEnd >= now
                    && b.Status == BudgetStatus.Active)
                .ToListAsync(cancellationToken);
        }

        public async Task<Budget?> GetByCategoryAsync(
            Guid userId,
            string category,
            DateTime periodStart,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(b => b.UserId == userId
                    && b.Category == category
                    && b.PeriodStart == periodStart, cancellationToken);
        }

        public async Task<IEnumerable<Budget>> GetExceededBudgetsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(b => b.UserId == userId && b.SpentAmount > b.AllocatedAmount)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateSpentAmountAsync(Guid budgetId, decimal amount, CancellationToken cancellationToken = default)
        {
            var budget = await GetByIdAsync(budgetId, cancellationToken);
            if (budget != null)
            {
                budget.SpentAmount += amount;
                budget.UpdatedAt = DateTime.UtcNow;

                // Update status
                if (budget.SpentAmount > budget.AllocatedAmount)
                    budget.Status = BudgetStatus.Exceeded;
                else if (budget.UtilizationPercentage >= 90)
                    budget.Status = BudgetStatus.Warning;

                await UpdateAsync(budget, cancellationToken);
            }
        }
    }
}