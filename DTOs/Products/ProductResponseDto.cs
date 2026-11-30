// DTOs/Products/ProductDtos.cs
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Products;
public record ProductResponseDto(
    uint Id,
    string Title,
    decimal Price,
    string Description,
    string Category,
    string Image,
    uint Stock,
    decimal RatingRate,
    uint RatingCount,
    DateTime CreatedAt
);