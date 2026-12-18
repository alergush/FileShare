using FileShare.Application.Transfers.Dtos;

using FluentValidation;

namespace FileShare.Application.Transfers.Validators;

public sealed class TransferFileRequestValidator : AbstractValidator<TransferFileRequest>
{
    private const int MaxFileNameLength = 256;
    private const int MaxContentTypeLength = 256;

    public TransferFileRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(MaxFileNameLength);

        RuleFor(x => x.SizeBytes)
            .GreaterThan(0);

        RuleFor(x => x.ContentType)
            .MaximumLength(MaxContentTypeLength)
            .Matches(@"^[^\s/]+/[^\s/]+$")
            .WithMessage("'{PropertyName}' must have the form 'type/subtype'.")
            .When(x => !string.IsNullOrEmpty(x.ContentType));
    }
}
