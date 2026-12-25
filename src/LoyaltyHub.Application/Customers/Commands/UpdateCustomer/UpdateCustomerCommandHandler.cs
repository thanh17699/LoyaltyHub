using LoyaltyHub.Application.Common.Interfaces;
using LoyaltyHub.Application.Customers.DTOs;
using MediatR;

namespace LoyaltyHub.Application.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler
    : IRequestHandler<UpdateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;

    public UpdateCustomerCommandHandler(
        ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto> Handle(
        UpdateCustomerCommand request,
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

        var email = string.IsNullOrWhiteSpace(request.Email)
            ? null
            : request.Email.Trim().ToLowerInvariant();

        var phoneNumber = request.PhoneNumber.Trim();

        // 2. Check duplicate Email (exclude current customer)
        if (email is not null)
        {
            var emailExists =
                await _customerRepository.ExistsByEmailAsync(
                    email,
                    excludeCustomerId: customer.Id,
                    cancellationToken: cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }
        }

        // 3. Check duplicate PhoneNumber (exclude current customer)
        var phoneExists =
            await _customerRepository.ExistsByPhoneNumberAsync(
                phoneNumber,
                excludeCustomerId: customer.Id,
                cancellationToken: cancellationToken);

        if (phoneExists)
        {
            throw new InvalidOperationException(
                "Phone number already exists.");
        }

        // 4. Update Domain Entity
        customer.UpdateProfile(
            request.FirstName,
            request.LastName,
            email,
            phoneNumber,
            request.DateOfBirth,
            request.Gender);

        // 5. Save changes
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
