using System.Net;
using System.Security.Claims;

using FileShare.Api.Auth;
using FileShare.Api.Filters;
using FileShare.Api.Infrastructure;
using FileShare.Application.Transfers;
using FileShare.Application.Transfers.Dtos;

using Microsoft.AspNetCore.Http.HttpResults;

namespace FileShare.Api.Endpoints;

public static class TransferEndpoints
{
    public static IEndpointRouteBuilder MapTransferEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transfers")
            .WithTags("Transfers");

        group.MapPost("/", InitiateAsync)
            .WithSummary("Starts a transfer and returns upload URLs for its files.")
            .WithValidation<InitiateTransferRequest>();

        group.MapPost("/{id:int}/complete", CompleteAsync)
            .WithSummary("Verifies the uploaded files and activates the transfer.")
            .WithValidation<CompleteTransferRequest>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Results<Ok<InitiateTransferResponse>, ProblemHttpResult>> InitiateAsync(
        InitiateTransferRequest request,
        ClaimsPrincipal user,
        HttpContext httpContext,
        ITransferService transferService,
        CancellationToken cancellationToken)
    {
        int? userId = user.Identity?.IsAuthenticated == true ? user.GetUserId() : null;
        var ipAddress = httpContext.Connection.RemoteIpAddress ?? IPAddress.None;

        var result = await transferService.InitiateAsync(request, userId, ipAddress, cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }

    private static async Task<Results<Ok<CompleteTransferResponse>, ProblemHttpResult>> CompleteAsync(
        int id,
        CompleteTransferRequest request,
        ClaimsPrincipal user,
        ITransferService transferService,
        CancellationToken cancellationToken)
    {
        int? userId = user.Identity?.IsAuthenticated == true ? user.GetUserId() : null;

        var result = await transferService.CompleteAsync(id, request, userId, cancellationToken);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }
}
