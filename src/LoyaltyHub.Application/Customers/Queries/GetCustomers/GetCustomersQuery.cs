using LoyaltyHub.Application.Common.Models;
using LoyaltyHub.Application.Customers.DTOs;
using LoyaltyHub.Domain.Enums;
using MediatR;

namespace LoyaltyHub.Application.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery(
    string? Keyword,
    CustomerStatus? Status,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PagedResult<CustomerDto>>;
