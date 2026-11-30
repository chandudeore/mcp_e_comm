// Repositories/Interfaces/IUserRepository.cs
using EcommerceApi.Entities;

namespace EcommerceApi.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email);
    Task<User> CreateAsync(User user);
}