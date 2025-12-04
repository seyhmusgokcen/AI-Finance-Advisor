namespace FinanceAdvisor.ML.Models
{
    using Microsoft.ML.Data;

    /// <summary>
    /// Output model for category classification
    /// </summary>
    public class CategoryClassificationOutput
    {
        [ColumnName("PredictedLabel")]
        public string PredictedCategory { get; set; } = string.Empty;

        [ColumnName("Score")]
        public float[] Confidence { get; set; } = Array.Empty<float>();
    }
}