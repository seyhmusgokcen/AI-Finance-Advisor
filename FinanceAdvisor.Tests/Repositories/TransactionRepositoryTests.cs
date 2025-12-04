namespace FinanceAdvisor.Tests.Repositories
{
    using Xunit;
    using Microsoft.EntityFrameworkCore;
    using FinanceAdvisor.Infrastructure.Data;
    using FinanceAdvisor.Infrastructure.Repositories;
    using FinanceAdvisor.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System;
    using System.Linq;

    /// <summary>
    /// Integration tests for TransactionRepository
    /// </summary>
    public class TransactionRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly TransactionRepository _repository;

        public TransactionRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new TransactionRepository(_context);
        }

        [Fact]
        public async Task GetByUserIdAsync_ReturnsUserTransactions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                MonthlyIncome = 5000m,
                CreatedAt = DateTime.UtcNow
            };

            var transaction1 = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = DateTime.UtcNow,
                Amount = 100m,
                Category = "Food",
                Type = TransactionType.Expense,
                CreatedAt = DateTime.UtcNow
            };

            var transaction2 = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(), // Different user
                Date = DateTime.UtcNow,
                Amount = 200m,
                Category = "Shopping",
                Type = TransactionType.Expense,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.Transactions.AddRange(transaction1, transaction2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByUserIdAsync(userId);

            // Assert
            Assert.Single(result);
            Assert.Equal(transaction1.Id, result.First().Id);
        }

        [Fact]
        public async Task GetSpendingByCategoryAsync_ReturnsCorrectTotals()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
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
                    Amount = 100m,
                    Category = "Food",
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Date = DateTime.UtcNow.AddDays(-3),
                    Amount = 150m,
                    Category = "Food",
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Date = DateTime.UtcNow.AddDays(-2),
                    Amount = 200m,
                    Category = "Transportation",
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _context.Users.Add(user);
            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetSpendingByCategoryAsync(
                userId,
                DateTime.UtcNow.AddDays(-30),
                DateTime.UtcNow
            );

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(250m, result["Food"]);
            Assert.Equal(200m, result["Transportation"]);
        }

        [Fact]
        public async Task AddAsync_AddsTransaction()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                MonthlyIncome = 5000m,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = DateTime.UtcNow,
                Amount = 50m,
                Category = "Entertainment",
                Type = TransactionType.Expense,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var result = await _repository.AddAsync(transaction);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(transaction.Id, result.Id);

            var saved = await _context.Transactions.FindAsync(transaction.Id);
            Assert.NotNull(saved);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}