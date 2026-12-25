using LoyaltyHub.Application.Customers.DTOs;
using LoyaltyHub.Domain.Enums;
using MediatR;

namespace LoyaltyHub.Application.Customers.Commands.ChangeCustomerStatus;

public sealed record ChangeCustomerStatusCommand(
    Guid Id,
    CustomerStatus Status
) : IRequest<CustomerDto>;
