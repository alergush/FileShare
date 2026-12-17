using FileShare.Application.Auth.Dtos;
using FileShare.Domain.Entities;

namespace FileShare.Application.Auth;

internal static class UserMappings
{
    public static UserResponse ToUserResponse(this User user)
    {
        return new UserResponse(Email: user.Email, FullName: user.FullName);
    }
}
