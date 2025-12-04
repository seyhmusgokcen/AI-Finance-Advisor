namespace FinanceAdvisor.ML.Models
{
    using Microsoft.ML.Data;

    /// <summary>
    /// Output model for risk classification
    /// </summary>
    public class RiskClassificationOutput
    {
        [ColumnName("PredictedLabel")]
        public string PredictedRiskLevel { get; set; } = string.Empty;

        [ColumnName("Score")]
        public float[] Confidence { get; set; } = Array.Empty<float>();
    }
}