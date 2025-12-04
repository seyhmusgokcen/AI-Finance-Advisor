namespace FinanceAdvisor.ML.Models
{
    using Microsoft.ML.Data;

    /// <summary>
    /// Input model for spending prediction (Regression)
    /// </summary>
    public class SpendingPredictionInput
    {
        [LoadColumn(0)]
        public float MonthlyIncome { get; set; }

        [LoadColumn(1)]
        public float AverageMonthlySpending { get; set; }

        [LoadColumn(2)]
        public float DayOfMonth { get; set; }

        [LoadColumn(3)]
        public float TransactionCount { get; set; }

        [LoadColumn(4)]
        public float PreviousMonthSpending { get; set; }

        [LoadColumn(5)]
        public float SavingsRate { get; set; }

        [LoadColumn(6)]
        [ColumnName("Label")]
        public float PredictedSpending { get; set; }
    }
}