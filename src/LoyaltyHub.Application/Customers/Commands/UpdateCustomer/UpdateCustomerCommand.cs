using LoyaltyHub.Application.Customers.DTOs;
using LoyaltyHub.Domain.Enums;
using MediatR;

namespace LoyaltyHub.Application.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string PhoneNumber,
    DateOnly? DateOfBirth,
    Gender? Gender
) : IRequest<CustomerDto>;
