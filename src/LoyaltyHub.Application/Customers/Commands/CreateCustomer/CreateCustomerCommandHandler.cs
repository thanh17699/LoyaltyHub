using LoyaltyHub.Application.Common.Interfaces;
using LoyaltyHub.Application.Customers.DTOs;
using LoyaltyHub.Domain.Entities;
using MediatR;

namespace LoyaltyHub.Application.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandHandler
    : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;

    public CreateCustomerCommandHandler(
        ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customerCode = request.CustomerCode.Trim();
        var phoneNumber = request.PhoneNumber.Trim();

        // 1. Check duplicate CustomerCode
        var codeExists = await _customerRepository.ExistsByCustomerCodeAsync(
            customerCode,
            cancellationToken: cancellationToken);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Customer code already exists.");
        }

        // 2. Check duplicate Email
        var email = string.IsNullOrWhiteSpace(request.Email)
            ? null
            : request.Email.Trim().ToLowerInvariant();

        if (email is not null)
        {
            var emailExists = await _customerRepository.ExistsByEmailAsync(
                email,
                cancellationToken: cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }
        }

        // 3. Check duplicate PhoneNumber
        var phoneExists = await _customerRepository.ExistsByPhoneNumberAsync(
            phoneNumber,
            cancellationToken: cancellationToken);

        if (phoneExists)
        {
            throw new InvalidOperationException(
                "Phone number already exists.");
        }

        // 4. Create Domain Entity
        var customer = Customer.Create(
            customerCode,
            request.FirstName,
            request.LastName,
            email,
            phoneNumber,
            request.DateOfBirth,
            request.Gender);

        // 5. Persist customer
        await _customerRepository.AddAsync(
            customer,
            cancellationToken);

        await _customerRepository.SaveChangesAsync(
            cancellationToken);

        // 6. Map Entity to DTO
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
