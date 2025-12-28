using RealEstateAPI.DTOs;

namespace RealEstateAPI.Services.Interfaces;

public interface IFavoriteService
{
    Task<List<FavoriteDto>> GetUserFavoritesAsync(int userId);
    Task<ToggleFavoriteResponseDto> ToggleFavoriteAsync(int userId, int propertyId);
    Task<bool> IsFavoriteAsync(int userId, int propertyId);
}
