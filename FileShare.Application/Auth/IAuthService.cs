using FileShare.Application.Auth.Dtos;
using FileShare.Domain.Common;

namespace FileShare.Application.Auth;

public interface IAuthService
{
    Task<Result<UserResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<Result<AuthenticatedUser>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserResponse>> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
}
