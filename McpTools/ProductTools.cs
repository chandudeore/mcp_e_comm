using System.ComponentModel;
using EcommerceApi.DTOs.Products;
using EcommerceApi.Services;
using ModelContextProtocol.Server;

namespace EcommerceApi.Mcp;

[McpServerToolType]
public sealed class ProductTools
{
    private readonly IProductService _productService;

    public ProductTools(IProductService productService)
    {
        _productService = productService;
    }

    [McpServerTool, Description("List or filter products by category, search term, price range, sorting, or pagination.")]
    public async Task<object> GetProducts(
        [Description("Optional category name such as 'mens clothing'")] string? category = null,
        [Description("Optional search keyword for title or description")] string? search = null,
        [Description("Page number starting at 1")] int page = 1,
        [Description("Page size (1 to 100)")] int pageSize = 10)
    {
        var query = new ProductQueryDto
        {
            Category = category,
            Search = search,
            Page = page,
        };
        return await _productService.GetAllAsync(query);
    }

    [McpServerTool, Description("Fetch a single product by its numeric ID.")]
    public async Task<object> GetProductById(
        [Description("Product ID greater than 0")] int id)
    {
        if (id <= 0)
            throw new ArgumentException("Product ID must be greater than 0.", nameof(id));

        return await _productService.GetByIdAsync((uint)id);
    }
}