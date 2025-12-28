using RealEstateAPI.Models;

namespace RealEstateAPI.DTOs;

public class PropertyDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Suburb { get; set; } = string.Empty;
    public string? PostCode { get; set; }
    public decimal Price { get; set; }
    public string ListingType { get; set; } = string.Empty;
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int CarSpots { get; set; }
    public string? Description { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public int? PropertySize { get; set; }
    public int? LandSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsFavorite { get; set; }
}

public class PropertyListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Suburb { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ListingType { get; set; } = string.Empty;
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int CarSpots { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsFavorite { get; set; }
}

public class PropertyFilterDto
{
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinBedrooms { get; set; }
    public int? MaxBedrooms { get; set; }
    public int? MinBathrooms { get; set; }
    public int? MaxBathrooms { get; set; }
    public string? Suburb { get; set; }
    public string? City { get; set; }
    public ListingType? ListingType { get; set; }
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = true;
}

public class PaginatedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
