namespace FinanceAdvisor.Domain.Interfaces
{
    using FinanceAdvisor.Domain.Entities;

    /// <summary>
    /// Repository interface for risk analysis operations
    /// </summary>
    public interface IRiskAnalysisRepository : IRepository<RiskAnalysis>
    {
        Task<RiskAnalysis?> GetLatestByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<RiskAnalysis>> GetHistoryByUserIdAsync(Guid userId, int count, CancellationToken cancellationToken = default);
    }
}