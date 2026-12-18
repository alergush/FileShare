using FileShare.Application.Abstractions.Persistence;
using FileShare.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace FileShare.Infrastructure.Persistence.Repositories;

public sealed class TransferRepository(AppDbContext context) : ITransferRepository
{
    public Task<Transfer?> GetByIdWithFilesAsync(int id, CancellationToken cancellationToken = default) =>
        context.Transfers
            .Include(t => t.SharedFiles)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        context.Transfers.AnyAsync(t => t.Code == code, cancellationToken);

    public Task AddAsync(Transfer transfer, CancellationToken cancellationToken = default)
    {
        context.Transfers.Add(transfer);
        return Task.CompletedTask;
    }
}
