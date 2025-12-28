using AutoMapper;
using RealEstateAPI.DTOs;
using RealEstateAPI.Models;
using RealEstateAPI.Repositories.Interfaces;
using RealEstateAPI.Services.Interfaces;

namespace RealEstateAPI.Services;

public class FavoriteService : IFavoriteService
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IMapper _mapper;
    
    public FavoriteService(
        IFavoriteRepository favoriteRepository,
        IPropertyRepository propertyRepository,
        IMapper mapper)
    {
        _favoriteRepository = favoriteRepository;
        _propertyRepository = propertyRepository;
        _mapper = mapper;
    }
    
    public async Task<List<FavoriteDto>> GetUserFavoritesAsync(int userId)
    {
        var favorites = await _favoriteRepository.GetByUserIdAsync(userId);
        
        return favorites.Select(f => new FavoriteDto
        {
            Id = f.Id,
            PropertyId = f.PropertyId,
            Property = _mapper.Map<PropertyListDto>(f.Property),
            CreatedAt = f.CreatedAt
        }).ToList();
    }
    
    public async Task<ToggleFavoriteResponseDto> ToggleFavoriteAsync(int userId, int propertyId)
    {
        // Check if property exists
        var property = await _propertyRepository.GetByIdAsync(propertyId);
        if (property == null)
        {
            return new ToggleFavoriteResponseDto
            {
                Success = false,
                IsFavorite = false,
                Message = "Property not found"
            };
        }
        
        // Check if already favorited
        var existingFavorite = await _favoriteRepository.GetAsync(userId, propertyId);
        
        if (existingFavorite != null)
        {
            // Remove from favorites
            await _favoriteRepository.RemoveAsync(existingFavorite);
            return new ToggleFavoriteResponseDto
            {
                Success = true,
                IsFavorite = false,
                Message = "Property removed from favorites"
            };
        }
        else
        {
            // Add to favorites
            var favorite = new Favorite
            {
                UserId = userId,
                PropertyId = propertyId
            };
            await _favoriteRepository.AddAsync(favorite);
            return new ToggleFavoriteResponseDto
            {
                Success = true,
                IsFavorite = true,
                Message = "Property added to favorites"
            };
        }
    }
    
    public async Task<bool> IsFavoriteAsync(int userId, int propertyId)
    {
        return await _favoriteRepository.ExistsAsync(userId, propertyId);
    }
}
