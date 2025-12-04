namespace FinanceAdvisor.Domain.Interfaces
{
    using FinanceAdvisor.Domain.Entities;

    /// <summary>
    /// Repository interface for recommendation-specific operations
    /// </summary>
    public interface IRecommendationRepository : IRepository<FinancialRecommendation>
    {
        Task<IEnumerable<FinancialRecommendation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<FinancialRecommendation>> GetUnreadByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<FinancialRecommendation>> GetByPriorityAsync(Guid userId, PriorityLevel priority, CancellationToken cancellationToken = default);
        Task MarkAsReadAsync(Guid recommendationId, CancellationToken cancellationToken = default);
    }
}