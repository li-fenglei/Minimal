using Minimal.Application.DTOs.Requests;
using Minimal.Application.DTOs.Responses;

namespace Minimal.Application.Interfaces;

public interface IUserService
{
    Task<UserResponse> CreateAsync(CreateUserRequest request);
    Task<UserResponse> GetByIdAsync(int id);
}