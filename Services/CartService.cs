// Services/CartService.cs
using EcommerceApi.DTOs.Cart;
using EcommerceApi.Middlewares;
using EcommerceApi.Repositories.Interfaces;

namespace EcommerceApi.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cart;
    private readonly IProductRepository _products;

    public CartService(ICartRepository cart, IProductRepository products)
    {
        _cart = cart;
        _products = products;
    }

    public Task<CartSummaryDto> GetCartAsync(uint userId) =>
        _cart.GetUserCartAsync(userId);

    public async Task<CartSummaryDto> AddItemAsync(uint userId, AddCartItemDto dto)
    {
        _ = await _products.FindByIdAsync(dto.ProductId)
            ?? throw new AppException("Cannot add non-existent product to cart", 404);

        return await _cart.UpsertItemAsync(userId, dto.ProductId, dto.Quantity);
    }

    public async Task RemoveItemAsync(uint userId, uint cartItemId)
    {
        var deleted = await _cart.RemoveItemAsync(userId, cartItemId);
        if (!deleted)
            throw new AppException("Cart item not found", 404);
    }
}