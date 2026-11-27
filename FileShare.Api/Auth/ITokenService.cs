using FileShare.Application.Auth;

namespace FileShare.Api.Auth;

public interface ITokenService
{
    TokenResult CreateToken(AuthenticatedUser user);
}
