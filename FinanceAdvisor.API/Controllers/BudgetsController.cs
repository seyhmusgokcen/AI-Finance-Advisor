namespace FinanceAdvisor.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.Application.DTOs;

    /// <summary>
    /// Controller for budget operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetRepository _budgetRepository;

        public BudgetsController(IBudgetRepository budgetRepository)
        {
            _budgetRepository = budgetRepository;
        }

        /// <summary>
        /// Gets active budgets for a user
        /// </summary>
        [HttpGet("user/{userId}/active")]
        public async Task<ActionResult<IEnumerable<BudgetDto>>> GetActiveBudgets(Guid userId)
        {
            var budgets = await _budgetRepository.GetActiveByUserIdAsync(userId);
            var dtos = budgets.Select(MapToDto);
            return Ok(dtos);
        }

        /// <summary>
        /// Creates a new budget
        /// </summary>
        [HttpPost("user/{userId}")]
        public async Task<ActionResult<BudgetDto>> CreateBudget(Guid userId, [FromBody] CreateBudgetDto dto)
        {
            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Category = dto.Category,
                AllocatedAmount = dto.AllocatedAmount,
                SpentAmount = 0,
                PeriodStart = dto.PeriodStart,
                PeriodEnd = dto.PeriodEnd,
                Status = BudgetStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _budgetRepository.AddAsync(budget);
            return CreatedAtAction(nameof(GetActiveBudgets), new { userId }, MapToDto(created));
        }

        private BudgetDto MapToDto(Budget budget)
        {
            return new BudgetDto
            {
                Id = budget.Id,
                Category = budget.Category,
                AllocatedAmount = budget.AllocatedAmount,
                SpentAmount = budget.SpentAmount,
                RemainingAmount = budget.RemainingAmount,
                UtilizationPercentage = budget.UtilizationPercentage,
                Status = budget.Status.ToString(),
                PeriodStart = budget.PeriodStart,
                PeriodEnd = budget.PeriodEnd
            };
        }
    }
}