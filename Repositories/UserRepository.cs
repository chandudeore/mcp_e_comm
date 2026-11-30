// Repositories/UserRepository.cs
using EcommerceApi.Data;
using EcommerceApi.Entities;
using EcommerceApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public Task<User?> FindByEmailAsync(string email) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower().Trim());

    public async Task<User> CreateAsync(User user)
    {
        user.Email = user.Email.ToLower().Trim();
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}