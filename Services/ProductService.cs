// Services/ProductService.cs
using EcommerceApi.Common;
using EcommerceApi.DTOs.Products;
using EcommerceApi.Entities;
using EcommerceApi.Middlewares;
using EcommerceApi.Repositories;
using EcommerceApi.Repositories.Interfaces;
using System.Threading.Tasks;

namespace EcommerceApi.Services;
public class ProductService : IProductService
{
    private readonly IProductRepository _products;
    public ProductService(IProductRepository products) => _products = products;

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        var entity = new Product
        {
            Title = dto.Title.Trim(),
            Price = dto.Price,
            Description = dto.Description.Trim(),
            Category = dto.Category.Trim(),
            Image = dto.Image.Trim(),
            Stock = dto.Stock,
            RatingRate = dto.RatingRate,
            RatingCount = dto.RatingCount
        };

        var saved = await _products.CreateAsync(entity);
        return Map(saved);
    }

    public async Task<ProductResponseDto> GetByIdAsync(uint id)
    {
        var product = await _products.FindByIdAsync(id)
            ?? throw new AppException("Product not found", 404);
        return Map(product);
    }

    public async Task<PagedResult<ProductResponseDto>> ListAsync(ProductQueryDto query)
    {
        var paged = await _products.FindAllDynamicAsync(query);
        return new PagedResult<ProductResponseDto>
        {
            Items = paged.Items.Select(Map).ToList(),
            Page = paged.Page,
            Limit = paged.Limit,
            Total = paged.Total,
            TotalPages = paged.TotalPages
        };
    }

    private static ProductResponseDto Map(Product p) =>
        new(p.Id, p.Title, p.Price, p.Description, p.Category, p.Image, p.Stock, p.RatingRate, p.RatingCount, p.CreatedAt);

    public async Task<PagedResult<ProductResponseDto>> GetAllAsync(ProductQueryDto query)
    {
        var items = await _products.GetAllAsync(query); 
        return items;
    }
}