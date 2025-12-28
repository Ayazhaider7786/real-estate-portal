using RealEstateAPI.DTOs;

namespace RealEstateAPI.Services.Interfaces;

public interface IPropertyService
{
    Task<PropertyDto?> GetByIdAsync(int id, int? userId = null);
    Task<PaginatedResultDto<PropertyListDto>> GetFilteredAsync(PropertyFilterDto filter, int? userId = null);
    Task<List<string>> GetSuburbsAsync();
    Task<List<string>> GetCitiesAsync();
}
