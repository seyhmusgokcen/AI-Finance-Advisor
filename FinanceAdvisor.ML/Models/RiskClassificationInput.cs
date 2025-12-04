namespace FinanceAdvisor.ML.Models
{
    using Microsoft.ML.Data;

    /// <summary>
    /// Input model for financial risk classification
    /// </summary>
    public class RiskClassificationInput
    {
        [LoadColumn(0)]
        public float IncomeToExpenseRatio { get; set; }

        [LoadColumn(1)]
        public float SavingsRate { get; set; }

        [LoadColumn(2)]
        public float SpendingVolatility { get; set; }

        [LoadColumn(3)]
        public float BudgetAdherence { get; set; }

        [LoadColumn(4)]
        public float EmergencyFundRatio { get; set; }

        [LoadColumn(5)]
        [ColumnName("Label")]
        public string RiskLevel { get; set; } = string.Empty;
    }
}