using LoyaltyHub.Application.Common.Interfaces;
using LoyaltyHub.Application.Customers.DTOs;
using MediatR;

namespace LoyaltyHub.Application.Customers.Commands.ChangeCustomerStatus;

public sealed class ChangeCustomerStatusCommandHandler
    : IRequestHandler<ChangeCustomerStatusCommand, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;

    public ChangeCustomerStatusCommandHandler(
        ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto> Handle(
        ChangeCustomerStatusCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Find customer
        var customer = await _customerRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (customer is null)
        {
            throw new KeyNotFoundException(
                $"Customer with ID '{request.Id}' was not found.");
        }

        // 2. Change status through Domain Entity
        customer.ChangeStatus(request.Status);

        // 3. Persist changes
        await _customerRepository.SaveChangesAsync(
            cancellationToken);

        // 4. Map Entity to DTO
        return new CustomerDto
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
        };
    }
}
