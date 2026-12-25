using LoyaltyHub.Application.Common.Models;
using LoyaltyHub.Domain.Entities;
using LoyaltyHub.Domain.Enums;

namespace LoyaltyHub.Application.Common.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Customer?> GetByCustomerCodeAsync(
        string customerCode,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCustomerCodeAsync(
        string customerCode,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByPhoneNumberAsync(
        string phoneNumber,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Customer>> GetPagedAsync(
        string? keyword,
        CustomerStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Customer customer,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}