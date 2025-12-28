using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateAPI.DTOs;
using RealEstateAPI.Services.Interfaces;

namespace RealEstateAPI.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    
    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }
    
    /// <summary>
    /// Get all properties with optional filters and pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResultDto<PropertyListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResultDto<PropertyListDto>>> GetProperties(
        [FromQuery] PropertyFilterDto filter)
    {
        var userId = GetUserIdFromClaims();
        var result = await _propertyService.GetFilteredAsync(filter, userId);
        return Ok(result);
    }
    
    /// <summary>
    /// Get a property by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PropertyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropertyDto>> GetProperty(int id)
    {
        var userId = GetUserIdFromClaims();
        var property = await _propertyService.GetByIdAsync(id, userId);
        
        if (property == null)
        {
            return NotFound(new { message = "Property not found" });
        }
        
        return Ok(property);
    }
    
    /// <summary>
    /// Get distinct suburbs for filter dropdown
    /// </summary>
    [HttpGet("suburbs")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<string>>> GetSuburbs()
    {
        var suburbs = await _propertyService.GetSuburbsAsync();
        return Ok(suburbs);
    }
    
    /// <summary>
    /// Get distinct cities for filter dropdown
    /// </summary>
    [HttpGet("cities")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<string>>> GetCities()
    {
        var cities = await _propertyService.GetCitiesAsync();
        return Ok(cities);
    }
    
    private int? GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
