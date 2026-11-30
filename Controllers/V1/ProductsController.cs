// Controllers/V1/ProductsController.cs
using Asp.Versioning;
using EcommerceApi.Common;
using EcommerceApi.DTOs.Products;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.V1;

//[ApiController]
//[ApiVersion("1.0")]
//[Route("api/v{version:apiVersion}/products")]
[Authorize]
public class ProductsController : BaseApiController
{
    private readonly IProductService _products;
    public ProductsController(IProductService products) => _products = products;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductResponseDto>>>> GetProductList([FromQuery] ProductQueryDto query)
    {
        var paged = await _products.ListAsync(query);
        return Ok(ApiResponse<IReadOnlyList<ProductResponseDto>>.Ok(
            paged.Items,
            "Products fetched",
            new { paged.Page, paged.Limit, paged.Total, paged.TotalPages }
        ));
    }

    [HttpGet("{id:uint}")]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> GetById(uint id)
    {
        var product = await _products.GetByIdAsync(id);
        return Ok(ApiResponse<ProductResponseDto>.Ok(product, "Product fetched"));
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> CreateProduct([FromBody] CreateProductDto dto)
    {
        var product = await _products.CreateAsync(dto);
        return StatusCode(201, ApiResponse<ProductResponseDto>.Ok(product, "Product created"));
    }
}