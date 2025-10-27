using Microsoft.AspNetCore.Mvc;
using MillionLuxury.Application.DTOs;
using MillionLuxury.Application.Interfaces;

namespace MillionLuxury.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly ILogger<PropertiesController> _logger;

    public PropertiesController(IPropertyService propertyService, ILogger<PropertiesController> logger)
    {
        _propertyService = propertyService ?? throw new ArgumentNullException(nameof(propertyService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get properties with optional filters
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResultDto<PropertyDto>>> GetProperties(
        [FromQuery] string? name,
        [FromQuery] string? address,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var filter = new PropertyFilterDto
        {
            Name = name,
            Address = address,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Page = page,
            PageSize = pageSize
        };

        var result = await _propertyService.GetPropertiesAsync(filter);
        return Ok(result);
    }

    /// <summary>
    /// Get property by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyDto>> GetPropertyById(string id)
    {
        var property = await _propertyService.GetPropertyByIdAsync(id);
        if (property == null)
            return NotFound(new { message = "Property not found" });

        return Ok(property);
    }

    /// <summary>
    /// Delete property by ID
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProperty(string id)
    {
        var result = await _propertyService.DeletePropertyAsync(id);
        if (!result)
            return NotFound(new { message = "Property not found" });

        return NoContent();
    }
}
