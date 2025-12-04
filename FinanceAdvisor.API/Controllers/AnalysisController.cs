namespace FinanceAdvisor.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using FinanceAdvisor.Application.Services;
    using FinanceAdvisor.Application.DTOs;

    /// <summary>
    /// Controller for financial analysis operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly IFinancialAnalysisService _analysisService;
        private readonly ILogger<AnalysisController> _logger;

        public AnalysisController(
            IFinancialAnalysisService analysisService,
            ILogger<AnalysisController> logger)
        {
            _analysisService = analysisService;
            _logger = logger;
        }

        /// <summary>
        /// Gets comprehensive financial analysis for a user
        /// </summary>
        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(FinancialAnalysisDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FinancialAnalysisDto>> GetAnalysis(
            Guid userId,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var analysis = await _analysisService.GetFinancialAnalysisAsync(userId, startDate, endDate);
                return Ok(analysis);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "User not found: {UserId}", userId);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating analysis for user {UserId}", userId);
                return StatusCode(500, new { message = "An error occurred while generating analysis" });
            }
        }

        /// <summary>
        /// Gets risk analysis for a user
        /// </summary>
        [HttpGet("{userId}/risk")]
        [ProducesResponseType(typeof(RiskAnalysisDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RiskAnalysisDto>> GetRiskAnalysis(Guid userId)
        {
            try
            {
                var riskAnalysis = await _analysisService.AnalyzeRiskAsync(userId);
                return Ok(riskAnalysis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing risk for user {UserId}", userId);
                return StatusCode(500, new { message = "An error occurred while analyzing risk" });
            }
        }

        /// <summary>
        /// Gets budget recommendations for a user
        /// </summary>
        [HttpGet("{userId}/budget-recommendations")]
        [ProducesResponseType(typeof(List<BudgetRecommendationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<BudgetRecommendationDto>>> GetBudgetRecommendations(Guid userId)
        {
            try
            {
                var recommendations = await _analysisService.GenerateBudgetRecommendationsAsync(userId);
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating budget recommendations for user {UserId}", userId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        /// <summary>
        /// Gets spending forecast for a user
        /// </summary>
        [HttpGet("{userId}/forecast")]
        [ProducesResponseType(typeof(SpendingForecastDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SpendingForecastDto>> GetSpendingForecast(Guid userId)
        {
            try
            {
                var forecast = await _analysisService.ForecastSpendingAsync(userId);
                return Ok(forecast);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error forecasting spending for user {UserId}", userId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        /// <summary>
        /// Gets personalized recommendations for a user
        /// </summary>
        [HttpGet("{userId}/recommendations")]
        [ProducesResponseType(typeof(List<FinancialRecommendationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<FinancialRecommendationDto>>> GetRecommendations(Guid userId)
        {
            try
            {
                var recommendations = await _analysisService.GenerateRecommendationsAsync(userId);
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating recommendations for user {UserId}", userId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }
}