using LoyaltyHub.Application.Common.Interfaces;
using LoyaltyHub.Application.Common.Models;
using LoyaltyHub.Application.Customers.DTOs;
using MediatR;

namespace LoyaltyHub.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersQueryHandler
    : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomersQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<PagedResult<CustomerDto>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _customerRepository.GetPagedAsync(
            request.Keyword?.Trim(),
            request.Status,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var customerDtos = result.Items
            .Select(customer => new CustomerDto
            {
                Id = customer.Id,
                CustomerCode = customer.CustomerCode,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                DateOfBirth = customer.DateOfBirth,
                Gender = customer.Gender,
                Status = customer.Status,
                CreatedAtUtc = customer.CreatedAtUtc,
                UpdatedAtUtc = customer.UpdatedAtUtc
            })
            .ToList();

        return new PagedResult<CustomerDto>
        {
            Items = customerDtos,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}
