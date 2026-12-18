using FileShare.Application.Transfers.Dtos;

using FluentValidation;

namespace FileShare.Application.Transfers.Validators;

public sealed class CompleteTransferRequestValidator : AbstractValidator<CompleteTransferRequest>
{
    private const int MaxUploadTokenLength = 128;

    public CompleteTransferRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.UploadToken)
            .NotEmpty()
            .MaximumLength(MaxUploadTokenLength);
    }
}
