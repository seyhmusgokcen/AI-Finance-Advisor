namespace FinanceAdvisor.Infrastructure.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Infrastructure.Data;

    /// <summary>
    /// Repository for risk analysis operations
    /// </summary>
    public class RiskAnalysisRepository : Repository<RiskAnalysis>, IRiskAnalysisRepository
    {
        public RiskAnalysisRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<RiskAnalysis?> GetLatestByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.AnalysisDate)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IEnumerable<RiskAnalysis>> GetHistoryByUserIdAsync(
            Guid userId,
            int count,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.AnalysisDate)
                .Take(count)
                .ToListAsync(cancellationToken);
        }
    }
}