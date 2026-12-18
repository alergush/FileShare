using FileShare.Application.Abstractions.Persistence;
using FileShare.Domain.Entities;
using FileShare.Domain.Enums;

using Microsoft.EntityFrameworkCore;

namespace FileShare.Infrastructure.Persistence.Repositories;

public sealed class SubscriptionRepository(AppDbContext context) : ISubscriptionRepository
{
    public Task<SubscriptionTier?> GetTierByNameAsync(string name, CancellationToken cancellationToken = default) =>
        context.SubscriptionTiers.FirstOrDefaultAsync(t => t.Name == name, cancellationToken);

    public Task<SubscriptionTier?> GetActiveTierForUserAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        context.UserSubscriptions
            .AsNoTracking()
            .Where(us => us.UserId == userId && us.Status == SubscriptionStatus.Active)
            .Select(us => us.SubscriptionTier)
            .FirstOrDefaultAsync(cancellationToken);

    public Task AddAsync(UserSubscription subscription, CancellationToken cancellationToken = default)
    {
        context.UserSubscriptions.Add(subscription);
        return Task.CompletedTask;
    }
}
