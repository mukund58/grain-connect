using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Application.DTOs;

namespace backend.Application.Interfaces;

public interface IUserService
{
    Task<UserAuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<UserAuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserAuthResult> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default);
    Task LogoutAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
