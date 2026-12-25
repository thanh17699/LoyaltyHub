using FluentValidation;
using LoyaltyHub.Domain.Enums;

namespace LoyaltyHub.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersQueryValidator
    : AbstractValidator<GetCustomersQuery>
{
    private const int MaxPageSize = 100;

    public GetCustomersQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, MaxPageSize)
            .WithMessage($"Page size must be between 1 and {MaxPageSize}.");

        RuleFor(x => x.Status)
            .Must(status =>
                !status.HasValue ||
                Enum.IsDefined(status.Value))
            .WithMessage("Customer status is invalid.");
    }
}
