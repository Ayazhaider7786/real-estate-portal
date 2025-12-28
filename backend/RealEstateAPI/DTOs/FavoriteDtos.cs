namespace RealEstateAPI.DTOs;

public class FavoriteDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public PropertyListDto Property { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public class ToggleFavoriteResponseDto
{
    public bool Success { get; set; }
    public bool IsFavorite { get; set; }
    public string Message { get; set; } = string.Empty;
}
