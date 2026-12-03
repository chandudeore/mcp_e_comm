using EcommerceApi.DTOs.Cart;
using EcommerceApi.Repositories.Interfaces;
using EcommerceApi.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;

namespace EcommerceApi.Mcp;

[McpServerToolType]
public sealed class CartTools
{
        private readonly ICartService _cartService;
    //    private readonly ICartRepository _cart;
    //    private readonly IProductRepository _products;

        public CartTools(ICartService cartService)
    {
        _cartService = cartService;
    }

    private static uint GetRequiredUserId(ClaimsPrincipal? user)
    {
        if (user?.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("Authentication is required to access cart tools.");

        var rawId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        if (!uint.TryParse(rawId, out var userId) || userId == 0)
            throw new UnauthorizedAccessException("Authenticated user ID claim is missing or invalid.");

        return userId;
    }

    [McpServerTool, Description("View all items currently in the authenticated user's shopping cart.")]
    public async Task<object> GetMyCart(
        ClaimsPrincipal? user = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetRequiredUserId(user);
        // Match the exact method name in your ICartService (e.g. GetCartAsync / GetUserCartAsync)
        return await _cartService.GetCartAsync(userId);
    }

    //    [McpServerTool, Description("Add a product to the authenticated user's cart or increase its quantity.")]
    //    public async Task<object> AddToCart(
    //        [Description("Numeric product ID to add")] int productId,
    //        [Description("Quantity to add (must be at least 1)")] int quantity = 1,
    //        ClaimsPrincipal? user = null,
    //        CancellationToken cancellationToken = default)
    //    {
    //        if (productId <= 0)
    //            throw new ArgumentException("Product ID must be greater than 0.", nameof(productId));
    //        if (quantity <= 0)
    //            throw new ArgumentException("Quantity must be at least 1.", nameof(quantity));

    //        var userId = GetRequiredUserId(user);
    //        var dto = AddCartItemDto{(uint)productId,(uint)quantity};

    //        // Match your ICartService add method signature
    //        return await _cartService.AddItemAsync(userId, dto);
    //    }

    //    [McpServerTool, Description("Update the quantity of an existing item in the authenticated user's cart.")]
    //    public async Task<object> UpdateCartItemQuantity(
    //        [Description("Numeric cart item ID")] int cartItemId,
    //        [Description("New quantity (must be at least 1)")] int quantity,
    //        ClaimsPrincipal? user = null,
    //        CancellationToken cancellationToken = default)
    //    {
    //        if (cartItemId <= 0 || quantity <= 0)
    //            throw new ArgumentException("Cart item ID and quantity must be greater than 0.");

    //        var userId = GetRequiredUserId(user);
    //        var dto = new UpdateCartItemDto { Quantity = (uint)quantity };

    //        // Match your ICartService update method signature
    //        return await _cartService.UpdateItemAsync(userId, (uint)cartItemId, dto);
    //    }

    //    [McpServerTool, Description("Remove an item from the authenticated user's cart by cart item ID.")]
    //    public async Task<object> RemoveFromCart(
    //        [Description("Numeric cart item ID to remove")] int cartItemId,
    //        ClaimsPrincipal? user = null,
    //        CancellationToken cancellationToken = default)
    //    {
    //        if (cartItemId <= 0)
    //            throw new ArgumentException("Cart item ID must be greater than 0.", nameof(cartItemId));

    //        var userId = GetRequiredUserId(user);
    //        await _cartService.RemoveItemAsync(userId, (uint)cartItemId);

    //        return new { removed = true, cartItemId };
    //    }
}