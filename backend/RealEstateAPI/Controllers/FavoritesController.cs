using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateAPI.DTOs;
using RealEstateAPI.Services.Interfaces;

namespace RealEstateAPI.Controllers;

[ApiController]
[Route("api/favorites")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;
    
    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }
    
    /// <summary>
    /// Get current user's favorite properties
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<FavoriteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<FavoriteDto>>> GetFavorites()
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var favorites = await _favoriteService.GetUserFavoritesAsync(userId.Value);
        return Ok(favorites);
    }
    
    /// <summary>
    /// Toggle favorite status for a property (add/remove)
    /// </summary>
    [HttpPost("{propertyId}")]
    [ProducesResponseType(typeof(ToggleFavoriteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ToggleFavoriteResponseDto>> ToggleFavorite(int propertyId)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var result = await _favoriteService.ToggleFavoriteAsync(userId.Value, propertyId);
        
        if (!result.Success)
        {
            return NotFound(result);
        }
        
        return Ok(result);
    }
    
    /// <summary>
    /// Check if a property is in user's favorites
    /// </summary>
    [HttpGet("{propertyId}/check")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<bool>> CheckFavorite(int propertyId)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var isFavorite = await _favoriteService.IsFavoriteAsync(userId.Value, propertyId);
        return Ok(isFavorite);
    }
    
    private int? GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
