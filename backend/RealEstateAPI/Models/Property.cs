using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateAPI.Models;

public enum ListingType
{
    Sale,
    Rent
}

public class Property
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Suburb { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string? PostCode { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    
    [Required]
    public ListingType ListingType { get; set; }
    
    [Range(0, 50)]
    public int Bedrooms { get; set; }
    
    [Range(0, 20)]
    public int Bathrooms { get; set; }
    
    [Range(0, 20)]
    public int CarSpots { get; set; }
    
    [MaxLength(5000)]
    public string? Description { get; set; }
    
    // Store image URLs as JSON array or comma-separated
    public string? ImageUrls { get; set; }
    
    [Range(0, 100000)]
    public int? PropertySize { get; set; } // in square meters
    
    [Range(0, 1000000)]
    public int? LandSize { get; set; } // in square meters
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Navigation property
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
