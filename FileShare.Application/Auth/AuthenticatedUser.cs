using FileShare.Domain.Enums;

namespace FileShare.Application.Auth;

public sealed record AuthenticatedUser(int Id, string Email, UserRole Role);
