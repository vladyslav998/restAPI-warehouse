using FluentValidation;

namespace Application.Items.Commands;

public sealed class DeleteItemCommandValidator : AbstractValidator<DeleteItemCommand>
{
    public DeleteItemCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}
