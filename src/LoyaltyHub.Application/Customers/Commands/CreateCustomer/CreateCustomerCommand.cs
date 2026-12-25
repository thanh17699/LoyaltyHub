using LoyaltyHub.Application.Customers.DTOs;
using LoyaltyHub.Domain.Enums;
using MediatR;

namespace LoyaltyHub.Application.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string CustomerCode,
    string FirstName,
    string LastName,
    string? Email,
    string PhoneNumber,
    DateOnly? DateOfBirth,
    Gender? Gender
) : IRequest<CustomerDto>;