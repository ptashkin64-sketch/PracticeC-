using Microsoft.AspNetCore.Mvc;
using NewProject32.Collectors.Interfaces;
using NewProject32.Services.Interfaces;

namespace NewProject32.Controllers
{
    [ApiController]
    [Route("api")]
    public class VersionCollectorController : ControllerBase
    {
        private readonly IVersionCollectorService _collectorService;
        private readonly ILogger<VersionCollectorController> _logger;

        public VersionCollectorController(
            IVersionCollectorService collectorService,
            ILogger<VersionCollectorController> logger)
        {
            _collectorService = collectorService;
            _logger = logger;
        }

        [HttpGet("products")]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllProductsWithVersions(CancellationToken cancellationToken)
        {
            try
            {
                var products = await _collectorService.GetAllProductsAsync(cancellationToken);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products with versions");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpPost("collect/{productName}")]
        [ProducesResponseType(typeof(CollectorResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CollectAndSave(string productName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                return BadRequest(new { error = "Product name is required" });
            }

            try
            {
                var result = await _collectorService.CollectAndSaveAsync(productName, cancellationToken);

                if (!result.Success)
                {
                    return BadRequest(new { error = result.ErrorMessage });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error collecting and saving for {ProductName}", productName);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpGet("collectors")]
        public IActionResult GetAvailableCollectors([FromServices] IEnumerable<IVersionCollector> collectors)
        {
            var availableCollectors = collectors.Select(c => new
            {
                c.ProductName,
                Type = c.GetType().Name
            });

            return Ok(availableCollectors);
        }

        [HttpGet("products/{productId}/versions")]
        [ProducesResponseType(typeof(PagedResponse<ProductVersionListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProductVersions(Guid productId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            try
            {
                if (page < 1)
                {
                    return BadRequest(new { error = "Page must be greater than or equal to 1" });
                }

                if (pageSize < 1 || pageSize > 100)
                {
                    return BadRequest(new { error = "Page size must be between 1 and 100" });
                }

                var result = await _collectorService.GetProductVersionsPagedAsync(
                    productId, page, pageSize, cancellationToken);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting versions for product {ProductId}", productId);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }
}
