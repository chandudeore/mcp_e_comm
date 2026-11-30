// Entities/CartItem.cs
namespace EcommerceApi.Entities;

public class CartItem
{
    public uint Id { get; set; }
    public uint UserId { get; set; }
    public uint ProductId { get; set; }
    public uint Quantity { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}