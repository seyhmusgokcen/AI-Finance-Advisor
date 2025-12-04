namespace FinanceAdvisor.Tests.Services
{
    using Xunit;
    using Moq;
    using FinanceAdvisor.Application.Services;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.ML.Services;
    using FinanceAdvisor.ML.Models;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System;
    using System.Linq;

    /// <summary>
    /// Unit tests for FinancialAnalysisService
    /// </summary>
    public class FinancialAnalysisServiceTests
    {
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IBudgetRepository> _budgetRepoMock;
        private readonly Mock<IRecommendationRepository> _recommendationRepoMock;
        private readonly Mock<IRiskAnalysisRepository> _riskAnalysisRepoMock;
        private readonly Mock<IMLModelService> _mlServiceMock;
        private readonly FinancialAnalysisService _service;

        public FinancialAnalysisServiceTests()
        {
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _budgetRepoMock = new Mock<IBudgetRepository>();
            _recommendationRepoMock = new Mock<IRecommendationRepository>();
            _riskAnalysisRepoMock = new Mock<IRiskAnalysisRepository>();
            _mlServiceMock = new Mock<IMLModelService>();

            _service = new FinancialAnalysisService(
                _transactionRepoMock.Object,
                _userRepoMock.Object,
                _budgetRepoMock.Object,
                _recommendationRepoMock.Object,
                _riskAnalysisRepoMock.Object,
                _mlServiceMock.Object
            );
        }

        [Fact]
        public async Task GetFinancialAnalysisAsync_ValidUser_ReturnsAnalysis()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = "test@example.com",
                FirstName = "John",
                LastName = "Doe",
                MonthlyIncome = 5000m,
                CreatedAt = DateTime.UtcNow
            };

            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Date = DateTime.UtcNow.AddDays(-5),
                    Amount = 1000m,
                    Category = "Food",
                    Type = TransactionType.Expense
                },
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Date = DateTime.UtcNow.AddDays(-10),
                    Amount = 5000m,
                    Category = "Salary",
                    Type = TransactionType.Income
                }
            };

            _userRepoMock.Setup(x => x.GetByIdAsync(userId, default))
                .ReturnsAsync(user);

            _transactionRepoMock.Setup(x => x.GetByUserIdAndDateRangeAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(transactions);

            _transactionRepoMock.Setup(x => x.GetSpendingByCategoryAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(new Dictionary<string, decimal> { { "Food", 1000m } });

            _mlServiceMock.Setup(x => x.ClassifyRiskAsync(It.IsAny<RiskClassificationInput>()))
                .ReturnsAsync(new RiskClassificationOutput
                {
                    PredictedRiskLevel = "Low",
                    Confidence = new float[] { 0.9f, 0.05f, 0.03f, 0.02f }
                });

            _mlServiceMock.Setup(x => x.PredictSpendingAsync(It.IsAny<SpendingPredictionInput>()))
                .ReturnsAsync(new SpendingPredictionOutput { PredictedSpending = 1200f });

            // Act
            var result = await _service.GetFinancialAnalysisAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            Assert.Equal(5000m, result.TotalIncome);
            Assert.Equal(1000m, result.TotalExpenses);
            Assert.Equal(4000m, result.NetSavings);
            Assert.True(result.SavingsRate > 0);
        }

        [Fact]
        public async Task GetFinancialAnalysisAsync_InvalidUser_ThrowsException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _userRepoMock.Setup(x => x.GetByIdAsync(userId, default))
                .ReturnsAsync((User?)null);

            _transactionRepoMock.Setup(x => x.GetByUserIdAndDateRangeAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(new List<Transaction>());

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GetFinancialAnalysisAsync(userId)
            );
        }

        [Fact]
        public async Task AnalyzeRiskAsync_HighRisk_ReturnsHighRiskAnalysis()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                MonthlyIncome = 3000m
            };

            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    UserId = userId,
                    Date = DateTime.UtcNow.AddDays(-5),
                    Amount = 2800m,
                    Type = TransactionType.Expense
                }
            };

            _userRepoMock.Setup(x => x.GetByIdAsync(userId, default))
                .ReturnsAsync(user);

            _transactionRepoMock.Setup(x => x.GetByUserIdAndDateRangeAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(transactions);

            _budgetRepoMock.Setup(x => x.GetActiveByUserIdAsync(userId, default))
                .ReturnsAsync(new List<Budget>());

            _mlServiceMock.Setup(x => x.ClassifyRiskAsync(It.IsAny<RiskClassificationInput>()))
                .ReturnsAsync(new RiskClassificationOutput
                {
                    PredictedRiskLevel = "High",
                    Confidence = new float[] { 0.05f, 0.1f, 0.8f, 0.05f }
                });

            // Act
            var result = await _service.AnalyzeRiskAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("High", result.RiskLevel);
            Assert.True(result.RiskFactors.Any());
        }

        [Fact]
        public async Task GenerateBudgetRecommendationsAsync_ReturnsRecommendations()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, MonthlyIncome = 5000m };

            var spendingByCategory = new Dictionary<string, decimal>
            {
                { "Food", 1500m },
                { "Transportation", 600m }
            };

            _userRepoMock.Setup(x => x.GetByIdAsync(userId, default))
                .ReturnsAsync(user);

            _transactionRepoMock.Setup(x => x.GetSpendingByCategoryAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(spendingByCategory);

            // Act
            var result = await _service.GenerateBudgetRecommendationsAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, r => r.Category == "Food");
            Assert.Contains(result, r => r.Category == "Transportation");
        }

        [Fact]
        public async Task ForecastSpendingAsync_ValidData_ReturnsForecast()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, MonthlyIncome = 5000m };

            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    UserId = userId,
                    Date = DateTime.UtcNow.AddDays(-30),
                    Amount = 1000m,
                    Type = TransactionType.Expense
                }
            };

            _userRepoMock.Setup(x => x.GetByIdAsync(userId, default))
                .ReturnsAsync(user);

            _transactionRepoMock.Setup(x => x.GetByUserIdAndDateRangeAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(transactions);

            _transactionRepoMock.Setup(x => x.GetSpendingByCategoryAsync(
                userId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), default))
                .ReturnsAsync(new Dictionary<string, decimal> { { "Food", 500m } });

            _mlServiceMock.Setup(x => x.PredictSpendingAsync(It.IsAny<SpendingPredictionInput>()))
                .ReturnsAsync(new SpendingPredictionOutput { PredictedSpending = 1100f });

            // Act
            var result = await _service.ForecastSpendingAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.PredictedMonthlySpending > 0);
            Assert.True(result.ConfidenceLevel > 0);
        }
    }
}