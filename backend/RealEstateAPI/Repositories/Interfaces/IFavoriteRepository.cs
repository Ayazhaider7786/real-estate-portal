using RealEstateAPI.Models;

namespace RealEstateAPI.Repositories.Interfaces;

public interface IFavoriteRepository
{
    Task<Favorite?> GetAsync(int userId, int propertyId);
    Task<List<Favorite>> GetByUserIdAsync(int userId);
    Task<List<int>> GetPropertyIdsByUserIdAsync(int userId);
    Task<Favorite> AddAsync(Favorite favorite);
    Task RemoveAsync(Favorite favorite);
    Task<bool> ExistsAsync(int userId, int propertyId);
}
