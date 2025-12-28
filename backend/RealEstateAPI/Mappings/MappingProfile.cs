using AutoMapper;
using RealEstateAPI.DTOs;
using RealEstateAPI.Models;

namespace RealEstateAPI.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();
        
        // Property mappings
        CreateMap<Property, PropertyDto>()
            .ForMember(dest => dest.ListingType, 
                opt => opt.MapFrom(src => src.ListingType.ToString()))
            .ForMember(dest => dest.ImageUrls, 
                opt => opt.MapFrom(src => ParseImageUrls(src.ImageUrls)));
                
        CreateMap<Property, PropertyListDto>()
            .ForMember(dest => dest.ListingType, 
                opt => opt.MapFrom(src => src.ListingType.ToString()))
            .ForMember(dest => dest.ThumbnailUrl, 
                opt => opt.MapFrom(src => GetFirstImageUrl(src.ImageUrls)));
    }
    
    private static List<string> ParseImageUrls(string? imageUrls)
    {
        if (string.IsNullOrWhiteSpace(imageUrls))
            return new List<string>();
            
        return imageUrls.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(url => url.Trim())
            .ToList();
    }
    
    private static string? GetFirstImageUrl(string? imageUrls)
    {
        if (string.IsNullOrWhiteSpace(imageUrls))
            return null;
            
        var urls = imageUrls.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return urls.Length > 0 ? urls[0].Trim() : null;
    }
}
