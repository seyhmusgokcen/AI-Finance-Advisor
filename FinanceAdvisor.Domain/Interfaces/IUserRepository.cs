namespace FinanceAdvisor.Domain.Interfaces
{
    using FinanceAdvisor.Domain.Entities;

    /// <summary>
    /// Repository interface for user-specific operations
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<User?> GetWithTransactionsAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<User?> GetWithBudgetsAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    }
}