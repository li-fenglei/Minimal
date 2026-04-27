using Minimal.Domain.Entities;

namespace Minimal.Application.Interfaces;

public interface IUserRepository
{
    Task<User> GetByIdAsync(int id);
    Task AddAsync(User user);
}