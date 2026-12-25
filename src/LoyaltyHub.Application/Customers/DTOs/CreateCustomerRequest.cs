using LoyaltyHub.Domain.Enums;

namespace LoyaltyHub.Application.Customers.DTOs;

public class CreateCustomerRequest
{
    public string CustomerCode { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string PhoneNumber { get; init; } = string.Empty;

    public DateOnly? DateOfBirth { get; init; }

    public Gender? Gender { get; init; }
}