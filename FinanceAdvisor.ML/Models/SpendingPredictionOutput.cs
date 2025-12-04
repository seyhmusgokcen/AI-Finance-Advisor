namespace FinanceAdvisor.ML.Models
{
    using Microsoft.ML.Data;

    /// <summary>
    /// Output model for spending prediction
    /// </summary>
    public class SpendingPredictionOutput
    {
        [ColumnName("Score")]
        public float PredictedSpending { get; set; }
    }
}