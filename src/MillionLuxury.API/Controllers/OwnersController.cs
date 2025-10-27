using Microsoft.AspNetCore.Mvc;
using MillionLuxury.Application.DTOs;
using MillionLuxury.Application.Interfaces;

namespace MillionLuxury.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerService _ownerService;
    private readonly ILogger<OwnersController> _logger;

    public OwnersController(IOwnerService ownerService, ILogger<OwnersController> logger)
    {
        _ownerService = ownerService ?? throw new ArgumentNullException(nameof(ownerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all owners
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<OwnerDto>>> GetOwners()
    {
        var owners = await _ownerService.GetOwnersAsync();
        return Ok(owners);
    }

    /// <summary>
    /// Get owner by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<OwnerDto>> GetOwnerById(string id)
    {
        var owner = await _ownerService.GetOwnerByIdAsync(id);
        if (owner == null)
            return NotFound(new { message = "Owner not found" });

        return Ok(owner);
    }
}
