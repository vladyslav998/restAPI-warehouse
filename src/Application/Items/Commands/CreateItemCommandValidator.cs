using FluentValidation;

namespace Application.Items.Commands;

public sealed class CreateItemCommandValidator : AbstractValidator<CreateItemCommand>
{
    public CreateItemCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(500);
        RuleFor(x => x.WarehouseId).NotEmpty();
        RuleFor(x => x.CategoryIds).NotNull().NotEmpty();
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
        RuleForEach(x => x.CategoryIds).NotEmpty();
        RuleFor(x => x.Attributes!.Weight)
            .GreaterThan(0)
            .When(x => x.Attributes?.Weight is not null);
        RuleFor(x => x.Attributes!.Sku).MaximumLength(100).When(x => x.Attributes?.Sku is not null);
        RuleFor(x => x.Attributes!.Unit).MaximumLength(50).When(x => x.Attributes?.Unit is not null);
        RuleFor(x => x.Attributes!.Manufacturer).MaximumLength(255)
            .When(x => x.Attributes?.Manufacturer is not null);
    }
}
