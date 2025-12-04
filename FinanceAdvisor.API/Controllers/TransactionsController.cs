namespace FinanceAdvisor.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using FinanceAdvisor.Domain.Interfaces;
    using FinanceAdvisor.Domain.Entities;
    using FinanceAdvisor.Application.DTOs;
    using FinanceAdvisor.ML.Services;
    using FinanceAdvisor.ML.Models;

    /// <summary>
    /// Controller for transaction operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IMLModelService _mlModelService;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(
            ITransactionRepository transactionRepository,
            IMLModelService mlModelService,
            ILogger<TransactionsController> logger)
        {
            _transactionRepository = transactionRepository;
            _mlModelService = mlModelService;
            _logger = logger;
        }

        /// <summary>
        /// Gets all transactions for a user
        /// </summary>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetByUserId(Guid userId)
        {
            var transactions = await _transactionRepository.GetByUserIdAsync(userId);
            var dtos = transactions.Select(t => MapToDto(t));
            return Ok(dtos);
        }

        /// <summary>
        /// Gets a single transaction by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransactionDto>> GetById(Guid id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();

            return Ok(MapToDto(transaction));
        }

        /// <summary>
        /// Creates a new transaction with AI category classification
        /// </summary>
        [HttpPost("user/{userId}")]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<TransactionDto>> Create(Guid userId, [FromBody] CreateTransactionDto dto)
        {
            try
            {
                // Use ML model to predict category if not provided
                string category = "Uncategorized";
                try
                {
                    var classificationInput = new CategoryClassificationInput
                    {
                        Description = dto.Description,
                        Merchant = dto.Merchant ?? "",
                        Amount = (float)dto.Amount,
                        DayOfWeek = (float)dto.Date.DayOfWeek
                    };

                    var prediction = await _mlModelService.ClassifyCategoryAsync(classificationInput);
                    category = prediction.PredictedCategory;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Category classification failed, using default");
                }

                var transaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Date = dto.Date,
                    Amount = dto.Amount,
                    Category = category,
                    Description = dto.Description,
                    Type = Enum.Parse<TransactionType>(dto.Type),
                    Merchant = dto.Merchant,
                    CreatedAt = DateTime.UtcNow
                };

                var created = await _transactionRepository.AddAsync(transaction);
                var result = MapToDto(created);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        /// <summary>
        /// Updates an existing transaction
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] TransactionDto dto)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();

            transaction.Date = dto.Date;
            transaction.Amount = dto.Amount;
            transaction.Category = dto.Category;
            transaction.Description = dto.Description;
            transaction.Type = Enum.Parse<TransactionType>(dto.Type);
            transaction.Merchant = dto.Merchant;
            transaction.UpdatedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction);
            return NoContent();
        }

        /// <summary>
        /// Deletes a transaction
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _transactionRepository.DeleteAsync(id);
            return NoContent();
        }

        private TransactionDto MapToDto(Transaction transaction)
        {
            return new TransactionDto
            {
                Id = transaction.Id,
                UserId = transaction.UserId,
                Date = transaction.Date,
                Amount = transaction.Amount,
                Category = transaction.Category,
                Description = transaction.Description,
                Type = transaction.Type.ToString(),
                Merchant = transaction.Merchant
            };
        }
    }
}