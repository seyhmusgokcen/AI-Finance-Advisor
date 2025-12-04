namespace FinanceAdvisor.ML.Services
{
    using FinanceAdvisor.ML.Models;

    /// <summary>
    /// Interface for ML model operations
    /// </summary>
    public interface IMLModelService
    {
        Task<SpendingPredictionOutput> PredictSpendingAsync(SpendingPredictionInput input);
        Task<CategoryClassificationOutput> ClassifyCategoryAsync(CategoryClassificationInput input);
        Task<RiskClassificationOutput> ClassifyRiskAsync(RiskClassificationInput input);
        Task TrainSpendingModelAsync(string trainingDataPath);
        Task TrainCategoryModelAsync(string trainingDataPath);
        Task TrainRiskModelAsync(string trainingDataPath);
    }
}