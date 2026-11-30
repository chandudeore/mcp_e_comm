// DTOs/Cart/CartDtos.cs
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Cart;

public record AddCartItemDto(
    [Required] uint ProductId,
    [Range(1, 1000)] uint Quantity = 1
);

public record CartItemResponseDto(
    uint CartItemId,
    uint ProductId,
    string Title,
    decimal Price,
    string Image,
    string Category,
    uint Quantity,
    decimal Subtotal
);

public record CartSummaryDto(
    IReadOnlyList<CartItemResponseDto> Items,
    decimal TotalAmount
);