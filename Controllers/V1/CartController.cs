// Controllers/V1/CartController.cs
using System.Security.Claims;
using Asp.Versioning;
using EcommerceApi.Common;
using EcommerceApi.DTOs.Cart;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.V1;

//[ApiController]
//[ApiVersion("1.0")]
[Authorize]
//[Route("api/v{version:apiVersion}/cart")]
public class CartController : BaseApiController
{
    private readonly ICartService _cart;
    public CartController(ICartService cart) => _cart = cart;

    private uint GetUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return uint.TryParse(idClaim, out var id) ? id : throw new UnauthorizedAccessException();
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> GetCart()
    {
        var summary = await _cart.GetCartAsync(GetUserId());
        return Ok(ApiResponse<CartSummaryDto>.Ok(summary, "Cart fetched"));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> AddItem([FromBody] AddCartItemDto dto)
    {
        var summary = await _cart.AddItemAsync(GetUserId(), dto);
        return StatusCode(201, ApiResponse<CartSummaryDto>.Ok(summary, "Item added to cart"));
    }

    [HttpDelete("{id:uint}")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveItem(uint id)
    {
        await _cart.RemoveItemAsync(GetUserId(), id);
        return Ok(ApiResponse<object>.Ok(new { }, "Item removed from cart"));
    }
}