using Minimal.Application.DTOs.Requests;
using Minimal.Application.DTOs.Responses;
using Minimal.Application.Interfaces;
using Minimal.Common.Exceptions;
using Minimal.Domain.Entities;

namespace Minimal.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        var user = new User(request.Name);
        await _repo.AddAsync(user);

        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name
        };
    }

    public async Task<UserResponse> GetByIdAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            throw new NotFoundException("User not found");

        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name
        };
    }
}
