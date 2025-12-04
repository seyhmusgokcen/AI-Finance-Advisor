namespace FinanceAdvisor.Application.Services
{
    using FinanceAdvisor.Application.DTOs;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.ML.Services;
    using FinanceAdvisor.ML.Models;
    using System.Transactions;
    using Transaction = Domain.Entities.Transaction;

    /// <summary>
    /// Service for comprehensive financial analysis using ML models
    /// </summary>
    public class FinancialAnalysisService : IFinancialAnalysisService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBudgetRepository _budgetRepository;
        private readonly IRecommendationRepository _recommendationRepository;
        private readonly IRiskAnalysisRepository _riskAnalysisRepository;
        private readonly IMLModelService _mlModelService;

        public FinancialAnalysisService(
            ITransactionRepository transactionRepository,
            IUserRepository userRepository,
            IBudgetRepository budgetRepository,
            IRecommendationRepository recommendationRepository,
            IRiskAnalysisRepository riskAnalysisRepository,
            IMLModelService mlModelService)
        {
            _transactionRepository = transactionRepository;
            _userRepository = userRepository;
            _budgetRepository = budgetRepository;
            _recommendationRepository = recommendationRepository;
            _riskAnalysisRepository = riskAnalysisRepository;
            _mlModelService = mlModelService;
        }

        /// <summary>
        /// Generates comprehensive financial analysis for a user
        /// </summary>
        public async Task<FinancialAnalysisDto> GetFinancialAnalysisAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
            var end = endDate ?? DateTime.UtcNow;

            var transactions = await _transactionRepository.GetByUserIdAndDateRangeAsync(userId, start, end);
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new InvalidOperationException("User not found");

            var totalIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            var totalExpenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            var spendingByCategory = await _transactionRepository.GetSpendingByCategoryAsync(userId, start, end);

            var analysis = new FinancialAnalysisDto
            {
                UserId = userId,
                AnalysisDate = DateTime.UtcNow,
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                NetSavings = totalIncome - totalExpenses,
                SavingsRate = totalIncome > 0 ? ((totalIncome - totalExpenses) / totalIncome) * 100 : 0,
                SpendingByCategory = spendingByCategory,
                RiskAnalysis = await AnalyzeRiskAsync(userId),
                BudgetRecommendations = await GenerateBudgetRecommendationsAsync(userId),
                Recommendations = await GenerateRecommendationsAsync(userId),
                SpendingForecast = await ForecastSpendingAsync(userId)
            };

            return analysis;
        }

        /// <summary>
        /// Analyzes financial risk using ML classification model
        /// </summary>
        public async Task<RiskAnalysisDto> AnalyzeRiskAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            var transactions = await _transactionRepository.GetByUserIdAndDateRangeAsync(
                userId,
                DateTime.UtcNow.AddMonths(-3),
                DateTime.UtcNow
            );

            var totalExpenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            var monthlyExpenses = totalExpenses / 3;
            var savingsRate = user.MonthlyIncome > 0 ? ((user.MonthlyIncome - monthlyExpenses) / user.MonthlyIncome) : 0;

            var budgets = await _budgetRepository.GetActiveByUserIdAsync(userId);
            var budgetAdherence = CalculateBudgetAdherence(budgets);
            var volatility = CalculateSpendingVolatility(transactions);

            var riskInput = new RiskClassificationInput
            {
                IncomeToExpenseRatio = user.MonthlyIncome > 0 ? (float)(user.MonthlyIncome / Math.Max(monthlyExpenses, 1)) : 0,
                SavingsRate = (float)savingsRate,
                SpendingVolatility = volatility,
                BudgetAdherence = budgetAdherence,
                EmergencyFundRatio = (float)(savingsRate * 3) // Simplified calculation
            };

            var riskPrediction = await _mlModelService.ClassifyRiskAsync(riskInput);

            var riskFactors = new List<string>();
            if (savingsRate < 0.1m) riskFactors.Add("Low savings rate");
            if (volatility > 0.3f) riskFactors.Add("High spending volatility");
            if (budgetAdherence < 0.7f) riskFactors.Add("Poor budget adherence");

            var riskAnalysis = new RiskAnalysisDto
            {
                RiskLevel = riskPrediction.PredictedRiskLevel,
                RiskScore = (decimal)(riskPrediction.Confidence.Max() * 100),
                SavingsRate = savingsRate * 100,
                VolatilityScore = (decimal)(volatility * 100),
                Analysis = GenerateRiskAnalysisText(riskPrediction.PredictedRiskLevel, riskFactors),
                RiskFactors = riskFactors
            };

            // Save to database
            var riskEntity = new RiskAnalysis
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                OverallRiskLevel = Enum.Parse<RiskLevel>(riskPrediction.PredictedRiskLevel),
                RiskScore = (decimal)riskPrediction.Confidence.Max(),
                SavingsRate = savingsRate,
                VolatilityScore = (decimal)volatility,
                Analysis = riskAnalysis.Analysis,
                AnalysisDate = DateTime.UtcNow
            };

            await _riskAnalysisRepository.AddAsync(riskEntity);

            return riskAnalysis;
        }

        /// <summary>
        /// Generates AI-powered budget recommendations
        /// </summary>
        public async Task<List<BudgetRecommendationDto>> GenerateBudgetRecommendationsAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            var spendingByCategory = await _transactionRepository.GetSpendingByCategoryAsync(
                userId,
                DateTime.UtcNow.AddMonths(-3),
                DateTime.UtcNow
            );

            var recommendations = new List<BudgetRecommendationDto>();

            foreach (var category in spendingByCategory)
            {
                var averageMonthlySpending = category.Value / 3;
                var recommendedAmount = CalculateRecommendedBudget(category.Key, averageMonthlySpending, user.MonthlyIncome);

                recommendations.Add(new BudgetRecommendationDto
                {
                    Category = category.Key,
                    RecommendedAmount = recommendedAmount,
                    CurrentSpending = averageMonthlySpending,
                    Reasoning = GenerateBudgetReasoning(category.Key, averageMonthlySpending, recommendedAmount)
                });
            }

            return recommendations;
        }

        /// <summary>
        /// Forecasts future spending using regression model
        /// </summary>
        public async Task<SpendingForecastDto> ForecastSpendingAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            var transactions = await _transactionRepository.GetByUserIdAndDateRangeAsync(
                userId,
                DateTime.UtcNow.AddMonths(-3),
                DateTime.UtcNow
            );

            var totalExpenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            var avgMonthlySpending = totalExpenses / 3;
            var transactionCount = transactions.Count();
            var previousMonthSpending = transactions
                .Where(t => t.Date >= DateTime.UtcNow.AddMonths(-1))
                .Sum(t => t.Amount);

            var savingsRate = user.MonthlyIncome > 0 ? (float)((user.MonthlyIncome - avgMonthlySpending) / user.MonthlyIncome) : 0;

            var predictionInput = new SpendingPredictionInput
            {
                MonthlyIncome = (float)user.MonthlyIncome,
                AverageMonthlySpending = (float)avgMonthlySpending,
                DayOfMonth = DateTime.UtcNow.Day,
                TransactionCount = transactionCount,
                PreviousMonthSpending = (float)previousMonthSpending,
                SavingsRate = savingsRate
            };

            var prediction = await _mlModelService.PredictSpendingAsync(predictionInput);

            var categoryForecasts = new Dictionary<string, decimal>();
            var spendingByCategory = await _transactionRepository.GetSpendingByCategoryAsync(
                userId,
                DateTime.UtcNow.AddMonths(-1),
                DateTime.UtcNow
            );

            foreach (var category in spendingByCategory)
            {
                categoryForecasts[category.Key] = category.Value * 1.05m; // Simple 5% increase estimation
            }

            return new SpendingForecastDto
            {
                PredictedMonthlySpending = (decimal)prediction.PredictedSpending,
                ConfidenceLevel = 85.0m, // Based on model training metrics
                CategoryForecasts = categoryForecasts
            };
        }

        /// <summary>
        /// Generates personalized financial recommendations
        /// </summary>
        public async Task<List<FinancialRecommendationDto>> GenerateRecommendationsAsync(Guid userId)
        {
            var recommendations = new List<FinancialRecommendationDto>();
            var riskAnalysis = await AnalyzeRiskAsync(userId);
            var spendingByCategory = await _transactionRepository.GetSpendingByCategoryAsync(
                userId,
                DateTime.UtcNow.AddMonths(-1),
                DateTime.UtcNow
            );

            // High spending category recommendation
            var highestCategory = spendingByCategory.OrderByDescending(c => c.Value).FirstOrDefault();
            if (highestCategory.Value > 0)
            {
                recommendations.Add(new FinancialRecommendationDto
                {
                    Id = Guid.NewGuid(),
                    Title = $"Optimize {highestCategory.Key} Spending",
                    Description = $"Your {highestCategory.Key} spending is ${highestCategory.Value:F2}. Consider reducing by 10-15% to improve savings.",
                    Type = "CategoryReduction",
                    Priority = "High",
                    PotentialSavings = highestCategory.Value * 0.15m,
                    Category = highestCategory.Key,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Savings rate recommendation
            if (riskAnalysis.SavingsRate < 20)
            {
                recommendations.Add(new FinancialRecommendationDto
                {
                    Id = Guid.NewGuid(),
                    Title = "Increase Your Savings Rate",
                    Description = $"Your current savings rate is {riskAnalysis.SavingsRate:F1}%. Aim for at least 20% to build financial resilience.",
                    Type = "SavingsOpportunity",
                    Priority = "Critical",
                    PotentialSavings = null,
                    Category = "Savings",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Save recommendations to database
            foreach (var rec in recommendations)
            {
                var entity = new FinancialRecommendation
                {
                    Id = rec.Id,
                    UserId = userId,
                    Title = rec.Title,
                    Description = rec.Description,
                    Type = Enum.Parse<RecommendationType>(rec.Type),
                    Priority = Enum.Parse<PriorityLevel>(rec.Priority),
                    PotentialSavings = rec.PotentialSavings,
                    Category = rec.Category,
                    IsRead = rec.IsRead,
                    CreatedAt = rec.CreatedAt
                };
                await _recommendationRepository.AddAsync(entity);
            }

            return recommendations;
        }

        // Helper methods
        private float CalculateBudgetAdherence(IEnumerable<Budget> budgets)
        {
            if (!budgets.Any()) return 1.0f;

            var adherenceScores = budgets.Select(b =>
                b.AllocatedAmount > 0 ? Math.Min(1.0f, (float)(1 - (b.SpentAmount - b.AllocatedAmount) / b.AllocatedAmount)) : 1.0f
            );

            return adherenceScores.Average();
        }

        private float CalculateSpendingVolatility(IEnumerable<Transaction> transactions)
        {
            var dailySpending = transactions
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Date.Date)
                .Select(g => (float)g.Sum(t => t.Amount))
                .ToList();

            if (dailySpending.Count < 2) return 0;

            var average = dailySpending.Average();
            var sumOfSquares = dailySpending.Sum(x => Math.Pow(x - average, 2));
            var stdDev = Math.Sqrt(sumOfSquares / dailySpending.Count);

            return average > 0 ? (float)(stdDev / average) : 0;
        }

        private decimal CalculateRecommendedBudget(string category, decimal currentSpending, decimal monthlyIncome)
        {
            var categoryPercentages = new Dictionary<string, decimal>
            {
                { "Housing", 0.30m },
                { "Food", 0.15m },
                { "Transportation", 0.15m },
                { "Utilities", 0.10m },
                { "Entertainment", 0.10m },
                { "Shopping", 0.10m },
                { "Healthcare", 0.10m }
            };

            var recommendedPercentage = categoryPercentages.ContainsKey(category) ? categoryPercentages[category] : 0.10m;
            var recommendedAmount = monthlyIncome * recommendedPercentage;

            return Math.Max(recommendedAmount, currentSpending * 0.9m);
        }

        private string GenerateBudgetReasoning(string category, decimal current, decimal recommended)
        {
            if (recommended < current)
                return $"Based on your income, consider reducing {category} spending by {(current - recommended):C} to align with financial best practices.";
            else if (recommended > current)
                return $"Your {category} spending is well-managed. You have room for {(recommended - current):C} more if needed.";
            else
                return $"Your {category} spending is optimal for your income level.";
        }

        private string GenerateRiskAnalysisText(string riskLevel, List<string> factors)
        {
            var analysis = $"Your financial risk level is {riskLevel}. ";

            if (factors.Any())
            {
                analysis += $"Key concerns: {string.Join(", ", factors)}. ";
            }

            return riskLevel switch
            {
                "Low" => analysis + "You're in a strong financial position. Continue maintaining good habits.",
                "Moderate" => analysis + "Consider addressing the identified concerns to improve your financial health.",
                "High" => analysis + "Take immediate action to reduce financial risk and build stability.",
                "Critical" => analysis + "Urgent action required. Consider consulting a financial advisor.",
                _ => analysis
            };
        }
    }
}