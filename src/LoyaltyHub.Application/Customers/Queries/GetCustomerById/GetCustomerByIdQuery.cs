using LoyaltyHub.Application.Customers.DTOs;
using MediatR;

namespace LoyaltyHub.Application.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto>;
