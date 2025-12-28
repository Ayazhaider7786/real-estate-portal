using AutoMapper;
using RealEstateAPI.DTOs;
using RealEstateAPI.Repositories.Interfaces;
using RealEstateAPI.Services.Interfaces;

namespace RealEstateAPI.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IMapper _mapper;
    
    public PropertyService(
        IPropertyRepository propertyRepository,
        IFavoriteRepository favoriteRepository,
        IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _favoriteRepository = favoriteRepository;
        _mapper = mapper;
    }
    
    public async Task<PropertyDto?> GetByIdAsync(int id, int? userId = null)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        
        if (property == null)
            return null;
            
        var dto = _mapper.Map<PropertyDto>(property);
        
        // Check if property is favorited by current user
        if (userId.HasValue)
        {
            dto.IsFavorite = await _favoriteRepository.ExistsAsync(userId.Value, id);
        }
        
        return dto;
    }
    
    public async Task<PaginatedResultDto<PropertyListDto>> GetFilteredAsync(PropertyFilterDto filter, int? userId = null)
    {
        var result = await _propertyRepository.GetFilteredAsync(filter);
        
        // Get user's favorite property IDs
        var favoriteIds = userId.HasValue 
            ? await _favoriteRepository.GetPropertyIdsByUserIdAsync(userId.Value) 
            : new List<int>();
        
        // Map to DTOs and set favorite status
        var items = result.Items.Select(p =>
        {
            var dto = _mapper.Map<PropertyListDto>(p);
            dto.IsFavorite = favoriteIds.Contains(p.Id);
            return dto;
        }).ToList();
        
        return new PaginatedResultDto<PropertyListDto>
        {
            Items = items,
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }
    
    public async Task<List<string>> GetSuburbsAsync()
    {
        return await _propertyRepository.GetDistinctSuburbsAsync();
    }
    
    public async Task<List<string>> GetCitiesAsync()
    {
        return await _propertyRepository.GetDistinctCitiesAsync();
    }
}
