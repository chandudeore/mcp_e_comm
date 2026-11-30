// Repositories/Interfaces/IProductRepository.cs
using EcommerceApi.Common;
using EcommerceApi.DTOs.Products;
using EcommerceApi.Entities;

namespace EcommerceApi.Repositories.Interfaces;

public interface IProductRepository
{
    Task<Product> CreateAsync(Product product);
    Task<Product?> FindByIdAsync(uint id);
    Task<PagedResult<Product>> FindAllDynamicAsync(ProductQueryDto query);
    Task<PagedResult<ProductResponseDto>> GetAllAsync(ProductQueryDto query);

}