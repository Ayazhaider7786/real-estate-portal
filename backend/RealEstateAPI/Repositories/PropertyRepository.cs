using Microsoft.EntityFrameworkCore;
using RealEstateAPI.Data;
using RealEstateAPI.DTOs;
using RealEstateAPI.Models;
using RealEstateAPI.Repositories.Interfaces;

namespace RealEstateAPI.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly ApplicationDbContext _context;
    
    public PropertyRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Property?> GetByIdAsync(int id)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
    }
    
    public async Task<PaginatedResultDto<Property>> GetFilteredAsync(PropertyFilterDto filter)
    {
        var query = _context.Properties.Where(p => p.IsActive).AsQueryable();
        
        // Apply filters
        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
            
        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            
        if (filter.MinBedrooms.HasValue)
            query = query.Where(p => p.Bedrooms >= filter.MinBedrooms.Value);
            
        if (filter.MaxBedrooms.HasValue)
            query = query.Where(p => p.Bedrooms <= filter.MaxBedrooms.Value);
            
        if (filter.MinBathrooms.HasValue)
            query = query.Where(p => p.Bathrooms >= filter.MinBathrooms.Value);
            
        if (filter.MaxBathrooms.HasValue)
            query = query.Where(p => p.Bathrooms <= filter.MaxBathrooms.Value);
            
        if (!string.IsNullOrWhiteSpace(filter.Suburb))
            query = query.Where(p => p.Suburb.ToLower().Contains(filter.Suburb.ToLower()));
            
        if (!string.IsNullOrWhiteSpace(filter.City))
            query = query.Where(p => p.City.ToLower().Contains(filter.City.ToLower()));
            
        if (filter.ListingType.HasValue)
            query = query.Where(p => p.ListingType == filter.ListingType.Value);
            
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.ToLower();
            query = query.Where(p => 
                p.Title.ToLower().Contains(searchTerm) ||
                p.Address.ToLower().Contains(searchTerm) ||
                p.Description!.ToLower().Contains(searchTerm) ||
                p.Suburb.ToLower().Contains(searchTerm) ||
                p.City.ToLower().Contains(searchTerm));
        }
        
        // Get total count before pagination
        var totalCount = await query.CountAsync();
        
        // Apply sorting
        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.SortDescending 
                ? query.OrderByDescending(p => p.Price) 
                : query.OrderBy(p => p.Price),
            "bedrooms" => filter.SortDescending 
                ? query.OrderByDescending(p => p.Bedrooms) 
                : query.OrderBy(p => p.Bedrooms),
            "date" => filter.SortDescending 
                ? query.OrderByDescending(p => p.CreatedAt) 
                : query.OrderBy(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };
        
        // Apply pagination
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
            
        return new PaginatedResultDto<Property>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }
    
    public async Task<List<Property>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await _context.Properties
            .Where(p => ids.Contains(p.Id) && p.IsActive)
            .ToListAsync();
    }
    
    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Properties.CountAsync(p => p.IsActive);
    }
    
    public async Task<List<string>> GetDistinctSuburbsAsync()
    {
        return await _context.Properties
            .Where(p => p.IsActive)
            .Select(p => p.Suburb)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();
    }
    
    public async Task<List<string>> GetDistinctCitiesAsync()
    {
        return await _context.Properties
            .Where(p => p.IsActive)
            .Select(p => p.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }
}
