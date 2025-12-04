namespace FinanceAdvisor.Infrastructure.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Infrastructure.Data;

    /// <summary>
    /// Repository for recommendation-specific operations
    /// </summary>
    public class RecommendationRepository : Repository<FinancialRecommendation>, IRecommendationRepository
    {
        public RecommendationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<FinancialRecommendation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<FinancialRecommendation>> GetUnreadByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(r => r.UserId == userId && !r.IsRead)
                .OrderByDescending(r => r.Priority)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<FinancialRecommendation>> GetByPriorityAsync(
            Guid userId,
            PriorityLevel priority,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(r => r.UserId == userId && r.Priority == priority)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task MarkAsReadAsync(Guid recommendationId, CancellationToken cancellationToken = default)
        {
            var recommendation = await GetByIdAsync(recommendationId, cancellationToken);
            if (recommendation != null)
            {
                recommendation.IsRead = true;
                await UpdateAsync(recommendation, cancellationToken);
            }
        }
    }
}