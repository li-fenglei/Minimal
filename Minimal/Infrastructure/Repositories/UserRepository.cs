using Minimal.Application.Interfaces;
using Minimal.Domain.Entities;

namespace Minimal.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private static readonly List<User> _users = new();
    private static int _id = 1;

    public Task AddAsync(User user)
    {
        typeof(User).GetProperty("Id")!
            .SetValue(user, _id++);

        _users.Add(user);
        return Task.CompletedTask;
    }

    public Task<User> GetByIdAsync(int id)
    {
        var user = _users.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(user);
    }
}