// Repositories/ProductRepository.cs
using EcommerceApi.Common;
using EcommerceApi.Data;
using EcommerceApi.DTOs.Products;
using EcommerceApi.Entities;
using EcommerceApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public async Task<Product> CreateAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public Task<Product?> FindByIdAsync(uint id) =>
        _db.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<PagedResult<Product>> FindAllDynamicAsync(ProductQueryDto query)
    {
        IQueryable<Product> q = _db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Category) &&
            !query.Category.Equals("all", StringComparison.OrdinalIgnoreCase) &&
            query.Category != "0")
        {
            var cat = query.Category.Trim();
            q = q.Where(p => p.Category == cat);
        }

        if (query.MinPrice.HasValue)
            q = q.Where(p => p.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            q = q.Where(p => p.Price <= query.MaxPrice.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            q = q.Where(p =>
                EF.Functions.Like(p.Title, term) ||
                EF.Functions.Like(p.Description, term) ||
                EF.Functions.Like(p.Category, term));
        }

        var total = await q.CountAsync();

        var asc = string.Equals(query.Order, "ASC", StringComparison.OrdinalIgnoreCase);
        q = (query.SortBy?.ToLower()) switch
        {
            "price" => asc ? q.OrderBy(p => p.Price) : q.OrderByDescending(p => p.Price),
            "title" => asc ? q.OrderBy(p => p.Title) : q.OrderByDescending(p => p.Title),
            "rating_rate" => asc ? q.OrderBy(p => p.RatingRate) : q.OrderByDescending(p => p.RatingRate),
            "created_at" => asc ? q.OrderBy(p => p.CreatedAt) : q.OrderByDescending(p => p.CreatedAt),
            _ => asc ? q.OrderBy(p => p.Id) : q.OrderByDescending(p => p.Id)
        };

        var page = Math.Max(1, query.Page);
        var limit = Math.Clamp(query.Limit, 1, 100);
        var items = await q
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync();

        return new PagedResult<Product>
        {
            Items = items,
            Page = page,
            Limit = limit,
            Total = total,
            TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)limit))
        };
    }

    public Task<PagedResult<ProductResponseDto>> GetAllAsync(ProductQueryDto query)
    {
        throw new NotImplementedException();
    }
}