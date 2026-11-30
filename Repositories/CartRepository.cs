
// Repositories/CartRepository.cs
using EcommerceApi.Data;
using EcommerceApi.DTOs.Cart;
using EcommerceApi.Entities;
using EcommerceApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;
    public CartRepository(AppDbContext db) => _db = db;

    public async Task<CartSummaryDto> GetUserCartAsync(uint userId)
    {
        var items = await _db.CartItems
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CartItemResponseDto(
                c.Id,
                c.ProductId,
                c.Product.Title,
                c.Product.Price,
                c.Product.Image,
                c.Product.Category,
                c.Quantity,
                c.Quantity * c.Product.Price
            ))
            .ToListAsync();

        return new CartSummaryDto(items, items.Sum(i => i.Subtotal));
    }

    public async Task<CartSummaryDto> UpsertItemAsync(uint userId, uint productId, uint quantity)
    {
        var existing = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _db.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            });
        }

        await _db.SaveChangesAsync();
        return await GetUserCartAsync(userId);
    }

    public async Task<bool> RemoveItemAsync(uint userId, uint cartItemId)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (item is null) return false;

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}