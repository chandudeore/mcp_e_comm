using EcommerceApi.DTOs.Cart;

public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync(uint userId);
    Task<CartSummaryDto> AddItemAsync(uint userId, AddCartItemDto dto);
    Task RemoveItemAsync(uint userId, uint cartItemId);
}
