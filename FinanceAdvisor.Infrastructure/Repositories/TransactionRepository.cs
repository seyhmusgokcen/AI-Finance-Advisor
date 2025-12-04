namespace FinanceAdvisor.Infrastructure.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Infrastructure.Data;

    /// <summary>
    /// Repository for transaction-specific operations
    /// </summary>
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Transaction>> GetByUserIdAndDateRangeAsync(
            Guid userId,
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(t => t.UserId == userId && t.Date >= startDate && t.Date <= endDate)
                .OrderByDescending(t => t.Date)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Transaction>> GetByCategoryAsync(
            Guid userId,
            string category,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(t => t.UserId == userId && t.Category == category)
                .OrderByDescending(t => t.Date)
                .ToListAsync(cancellationToken);
        }

        public async Task<decimal> GetTotalSpendingByUserAsync(
            Guid userId,
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(t => t.UserId == userId
                    && t.Type == TransactionType.Expense
                    && t.Date >= startDate
                    && t.Date <= endDate)
                .SumAsync(t => t.Amount, cancellationToken);
        }

        public async Task<Dictionary<string, decimal>> GetSpendingByCategoryAsync(
            Guid userId,
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(t => t.UserId == userId
                    && t.Type == TransactionType.Expense
                    && t.Date >= startDate
                    && t.Date <= endDate)
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(t => t.Amount) })
                .ToDictionaryAsync(x => x.Category, x => x.Total, cancellationToken);
        }
    }
}