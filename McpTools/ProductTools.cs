using EcommerceApi.DTOs.Products;
using EcommerceApi.Entities;
using EcommerceApi.Repositories.Interfaces;
using EcommerceApi.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;

namespace EcommerceApi.Mcp;

[McpServerToolType]
public sealed class ProductTools
{
    private readonly IProductService _productService;
    private readonly IProductRepository _products;

    public ProductTools(IProductService productService)
    {
        _productService = productService;
    }
    //public ProductService(IProductRepository products) => _products = products;

    [McpServerTool, Description("Search, filter, sort, and paginate products in the catalog.")]
    public async Task<object> SearchProducts(
        [Description("Filter by category (e.g. 'mens clothing', 'electronics')")] string? category = null,
        [Description("Keyword to search in title or description")] string? search = null,
        [Description("Minimum price filter")] decimal? minPrice = null,
        [Description("Maximum price filter")] decimal? maxPrice = null,
        [Description("Sort field (e.g. 'price', 'title', 'rating_rate')")] string? sortBy = null,
        [Description("Sort order: 'asc' or 'desc'")] string? sortOrder = "asc",
        [Description("Page number starting at 1")] int page = 1,
        [Description("Items per page (1 to 100)")] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new ProductQueryDto
        {
            Category = category,
            Search = search,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            SortBy = sortBy,
            //SortOrder = sortOrder,
            Page = page,
            //PageSize = pageSize
        };

        // Replace with the exact list method name your ProductsController calls on IProductService
        return await _productService.ListAsync(query);
    }

    [McpServerTool, Description("Get full details, pricing, rating, and stock for a product by ID.")]
    public async Task<object> GetProductById(
        [Description("Numeric product ID greater than 0")] int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Product ID must be greater than 0.", nameof(id));

        return await _productService.GetByIdAsync((uint)id);
    }

    [McpServerTool, Description("Create a new product in the catalog (requires admin role).")]
    public async Task<object> CreateProduct(
        [Description("Product title")] string title,
        [Description("Product price")] decimal price,
        [Description("Product description")] string description,
        [Description("Product category")] string category,
        [Description("Product image URL")] string image,
        [Description("Available stock quantity")] int stock,
        ClaimsPrincipal? user = null,
        CancellationToken cancellationToken = default)
    {
        if (user?.Identity?.IsAuthenticated != true || !user.IsInRole("admin"))
            throw new UnauthorizedAccessException("Admin role is required to create products.");

        if (price < 0 || stock < 0)
            throw new ArgumentException("Price and stock cannot be negative.");

        var dto = new Product
        {
            Title = title,
            Price = price,
            Description = description,
            Category = category,
            Image = image,
            Stock = (uint)stock
        };

        return await _products.CreateAsync(dto);
    }
}