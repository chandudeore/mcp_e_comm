using System.ComponentModel.DataAnnotations;

public record CreateProductDto(
    [Required, MaxLength(255)] string Title,
    [Range(0.01, 999999.99)] decimal Price,
    [Required] string Description,
    [Required, MaxLength(100)] string Category,
    [Required, MaxLength(500)] string Image,
    uint Stock = 10,
    [Range(0, 5)] decimal RatingRate = 0,
    uint RatingCount = 0
);
