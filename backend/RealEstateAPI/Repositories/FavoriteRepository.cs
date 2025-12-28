using Microsoft.EntityFrameworkCore;
using RealEstateAPI.Data;
using RealEstateAPI.Models;
using RealEstateAPI.Repositories.Interfaces;

namespace RealEstateAPI.Repositories;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly ApplicationDbContext _context;
    
    public FavoriteRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Favorite?> GetAsync(int userId, int propertyId)
    {
        return await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId);
    }
    
    public async Task<List<Favorite>> GetByUserIdAsync(int userId)
    {
        return await _context.Favorites
            .Include(f => f.Property)
            .Where(f => f.UserId == userId && f.Property.IsActive)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<List<int>> GetPropertyIdsByUserIdAsync(int userId)
    {
        return await _context.Favorites
            .Where(f => f.UserId == userId)
            .Select(f => f.PropertyId)
            .ToListAsync();
    }
    
    public async Task<Favorite> AddAsync(Favorite favorite)
    {
        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();
        return favorite;
    }
    
    public async Task RemoveAsync(Favorite favorite)
    {
        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
    }
    
    public async Task<bool> ExistsAsync(int userId, int propertyId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId);
    }
}
