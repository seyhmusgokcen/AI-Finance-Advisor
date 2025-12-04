namespace FinanceAdvisor.Application.Services
{
    using FinanceAdvisor.Application.DTOs;

    /// <summary>
    /// Service interface for financial analysis operations
    /// </summary>
    public interface IFinancialAnalysisService
    {
        Task<FinancialAnalysisDto> GetFinancialAnalysisAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<RiskAnalysisDto> AnalyzeRiskAsync(Guid userId);
        Task<List<BudgetRecommendationDto>> GenerateBudgetRecommendationsAsync(Guid userId);
        Task<SpendingForecastDto> ForecastSpendingAsync(Guid userId);
        Task<List<FinancialRecommendationDto>> GenerateRecommendationsAsync(Guid userId);
    }
}