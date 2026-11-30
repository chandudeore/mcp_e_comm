// Data/AppDbContext.cs
using EcommerceApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).HasColumnName("id");
            entity.Property(u => u.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            entity.Property(u => u.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.PasswordHash).HasColumnName("password_hash")
     .HasMaxLength(255)
     .IsRequired();
            entity.Property(u => u.Role).HasColumnName("role").HasMaxLength(20).HasDefaultValue("customer");
            entity.Property(u => u.Status).HasColumnName("status").HasDefaultValue(true);
            entity.Property(u => u.CreatedAt).HasColumnName("created_at");
            entity.Property(u => u.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
            entity.Property(p => p.Price).HasColumnName("price").HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(p => p.Description).HasColumnName("description").IsRequired();
            entity.Property(p => p.Category).HasColumnName("category").HasMaxLength(100).IsRequired();
            entity.HasIndex(p => p.Category);
            entity.Property(p => p.Image).HasColumnName("image").HasMaxLength(500).IsRequired();
            entity.Property(p => p.Stock).HasColumnName("stock").HasDefaultValue(0u);
            entity.Property(p => p.RatingRate).HasColumnName("rating_rate").HasColumnType("decimal(3,2)").HasDefaultValue(0m);
            entity.Property(p => p.RatingCount).HasColumnName("rating_count").HasDefaultValue(0u);
            entity.Property(p => p.CreatedAt).HasColumnName("created_at");
            entity.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("cart_items");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasColumnName("id");
            entity.Property(c => c.UserId).HasColumnName("user_id");
            entity.Property(c => c.ProductId).HasColumnName("product_id");
            entity.Property(c => c.Quantity).HasColumnName("quantity").HasDefaultValue(1u);
            entity.Property(c => c.CreatedAt).HasColumnName("created_at");
            entity.Property(c => c.UpdatedAt).HasColumnName("updated_at");

            entity.HasIndex(c => new { c.UserId, c.ProductId }).IsUnique();

            entity.HasOne(c => c.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}