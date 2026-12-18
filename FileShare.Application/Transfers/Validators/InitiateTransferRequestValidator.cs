using FileShare.Application.Transfers.Dtos;

using FluentValidation;

namespace FileShare.Application.Transfers.Validators;

public sealed class InitiateTransferRequestValidator : AbstractValidator<InitiateTransferRequest>
{
    public const int MaxFilesPerTransfer = 100;

    public InitiateTransferRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Files)
            .NotEmpty()
            .Must(files => files.Count <= MaxFilesPerTransfer)
            .WithMessage($"A transfer can contain at most {MaxFilesPerTransfer} files.");

        RuleForEach(x => x.Files)
            .SetValidator(new TransferFileRequestValidator());

        RuleFor(x => x.MaxDownloads)
            .NotNull()
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.ExpirationMinutes)
            .NotNull()
            .GreaterThanOrEqualTo(1);
    }
}
