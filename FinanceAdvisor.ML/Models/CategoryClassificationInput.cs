namespace FinanceAdvisor.ML.Models
{
    using Microsoft.ML.Data;

    /// <summary>
    /// Input model for transaction category classification
    /// </summary>
    public class CategoryClassificationInput
    {
        [LoadColumn(0)]
        public string Description { get; set; } = string.Empty;

        [LoadColumn(1)]
        public string Merchant { get; set; } = string.Empty;

        [LoadColumn(2)]
        public float Amount { get; set; }

        [LoadColumn(3)]
        public float DayOfWeek { get; set; }

        [LoadColumn(4)]
        [ColumnName("Label")]
        public string Category { get; set; } = string.Empty;
    }
}