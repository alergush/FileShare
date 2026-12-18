using FileShare.Domain.Entities;

namespace FileShare.Application.Abstractions.Persistence;

public interface ITransferRepository
{
    Task<Transfer?> GetByIdWithFilesAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task AddAsync(Transfer transfer, CancellationToken cancellationToken = default);
}
