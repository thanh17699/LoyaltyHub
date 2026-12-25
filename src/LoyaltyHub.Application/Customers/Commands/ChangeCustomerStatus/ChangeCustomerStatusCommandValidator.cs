using FluentValidation;
using LoyaltyHub.Domain.Enums;

namespace LoyaltyHub.Application.Customers.Commands.ChangeCustomerStatus;

public sealed class ChangeCustomerStatusCommandValidator
    : AbstractValidator<ChangeCustomerStatusCommand>
{
    public ChangeCustomerStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Customer ID is required.");

        RuleFor(x => x.Status)
            .Must(status => Enum.IsDefined(status))
            .WithMessage("Customer status is invalid.");
    }
}
