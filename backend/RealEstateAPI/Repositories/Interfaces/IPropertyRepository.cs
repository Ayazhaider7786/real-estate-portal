using RealEstateAPI.DTOs;
using RealEstateAPI.Models;

namespace RealEstateAPI.Repositories.Interfaces;

public interface IPropertyRepository
{
    Task<Property?> GetByIdAsync(int id);
    Task<PaginatedResultDto<Property>> GetFilteredAsync(PropertyFilterDto filter);
    Task<List<Property>> GetByIdsAsync(IEnumerable<int> ids);
    Task<int> GetTotalCountAsync();
    Task<List<string>> GetDistinctSuburbsAsync();
    Task<List<string>> GetDistinctCitiesAsync();
}
