namespace FinanceAdvisor.Tests.ML
{
    using Xunit;
    using FinanceAdvisor.ML.Services;
    using FinanceAdvisor.ML.Models;
    using System.Threading.Tasks;
    using System;

    /// <summary>
    /// Unit tests for ML Model Service
    /// </summary>
    public class MLModelServiceTests
    {
        [Fact]
        public void MLModelService_Initialization_Succeeds()
        {
            // Arrange & Act
            var service = new MLModelService("TestModels");

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public async Task PredictSpendingAsync_WithoutTrainedModel_ThrowsException()
        {
            // Arrange
            var service = new MLModelService("NonExistentPath");
            var input = new SpendingPredictionInput
            {
                MonthlyIncome = 5000f,
                AverageMonthlySpending = 3000f,
                DayOfMonth = 15f,
                TransactionCount = 50f,
                PreviousMonthSpending = 2900f,
                SavingsRate = 0.4f
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.PredictSpendingAsync(input)
            );
        }

        [Fact]
        public async Task ClassifyCategoryAsync_WithoutTrainedModel_ThrowsException()
        {
            // Arrange
            var service = new MLModelService("NonExistentPath");
            var input = new CategoryClassificationInput
            {
                Description = "Grocery shopping",
                Merchant = "Whole Foods",
                Amount = 75.50f,
                DayOfWeek = 3f
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ClassifyCategoryAsync(input)
            );
        }
    }
}