// Repositories/Interfaces/ICartRepository.cs
using EcommerceApi.DTOs.Cart;

namespace EcommerceApi.Repositories.Interfaces;

public interface ICartRepository
{
    Task<CartSummaryDto> GetUserCartAsync(uint userId);
    Task<CartSummaryDto> UpsertItemAsync(uint userId, uint productId, uint quantity);
    Task<bool> RemoveItemAsync(uint userId, uint cartItemId);
}
