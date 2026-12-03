using EcommerceApi.Common;
using EcommerceApi.DTOs.Products;

public interface IProductService
{
    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
    Task<ProductResponseDto> GetByIdAsync(uint id);
    Task<PagedResult<ProductResponseDto>> ListAsync(ProductQueryDto query);
}