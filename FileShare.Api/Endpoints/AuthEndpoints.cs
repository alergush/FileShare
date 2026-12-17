using System.Security.Claims;

using FileShare.Api.Auth;
using FileShare.Api.Filters;
using FileShare.Api.Infrastructure;
using FileShare.Application.Auth;
using FileShare.Application.Auth.Dtos;

using Microsoft.AspNetCore.Http.HttpResults;

namespace FileShare.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Auth");

        group.MapPost("/register", RegisterAsync)
            .WithSummary("Registers a new user with the Free subscription.")
            .WithValidation<RegisterRequest>()
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/login", LoginAsync)
            .WithSummary("Authenticates a user and returns an access token.")
            .WithValidation<LoginRequest>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/me", GetCurrentUserAsync)
            .WithSummary("Returns the currently authenticated user.")
            .RequireAuthorization()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return app;
    }

    private static async Task<Results<Created<UserResponse>, ProblemHttpResult>> RegisterAsync(
        RegisterRequest request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Created("/api/auth/me", result.Value);
    }

    private static async Task<Results<Ok<TokenResult>, ProblemHttpResult>> LoginAsync(
        LoginRequest request,
        IAuthService authService,
        ITokenService tokenService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        var token = tokenService.CreateToken(result.Value);

        return TypedResults.Ok(token);
    }

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> GetCurrentUserAsync(
        ClaimsPrincipal user,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.GetCurrentUserAsync(user.GetUserId(), cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }
}
