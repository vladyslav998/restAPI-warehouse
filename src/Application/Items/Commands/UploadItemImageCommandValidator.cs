using FluentValidation;

namespace Application.Items.Commands;

public sealed class UploadItemImageCommandValidator : AbstractValidator<UploadItemImageCommand>
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public UploadItemImageCommandValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Extension)
            .Must(extension => !string.IsNullOrWhiteSpace(extension)
                && AllowedExtensions.Contains(extension.ToLowerInvariant()))
            .WithMessage("Only JPG, JPEG, PNG and WEBP images are allowed.");
        RuleFor(x => x.Length).GreaterThan(0).LessThanOrEqualTo(5 * 1024 * 1024);
        RuleFor(x => x.Content).NotNull();
    }
}
