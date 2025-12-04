namespace FinanceAdvisor.Domain.Interfaces
{
    using FinanceAdvisor.Domain.Entities;

    /// <summary>
    /// Repository interface for transaction-specific operations
    /// </summary>
    public interface ITransactionRepository : IRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Transaction>> GetByUserIdAndDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
        Task<IEnumerable<Transaction>> GetByCategoryAsync(Guid userId, string category, CancellationToken cancellationToken = default);
        Task<decimal> GetTotalSpendingByUserAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
        Task<Dictionary<string, decimal>> GetSpendingByCategoryAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    }
}