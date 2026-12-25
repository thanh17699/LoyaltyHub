using LoyaltyHub.Application.Common.Interfaces;
using LoyaltyHub.Application.Common.Models;
using LoyaltyHub.Domain.Entities;
using LoyaltyHub.Domain.Enums;
using LoyaltyHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyHub.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly LoyaltyDbContext _context;

    public CustomerRepository(LoyaltyDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<Customer?> GetByCustomerCodeAsync(
        string customerCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(
                x => x.CustomerCode == customerCode,
                cancellationToken);
    }

    public async Task<bool> ExistsByCustomerCodeAsync(
        string customerCode,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers.AnyAsync(
            x => x.CustomerCode == customerCode
                 && (!excludeCustomerId.HasValue || x.Id != excludeCustomerId.Value),
            cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers.AnyAsync(
            x => x.Email == email
                 && (!excludeCustomerId.HasValue || x.Id != excludeCustomerId.Value),
            cancellationToken);
    }

    public async Task<bool> ExistsByPhoneNumberAsync(
        string phoneNumber,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers.AnyAsync(
            x => x.PhoneNumber == phoneNumber
                 && (!excludeCustomerId.HasValue || x.Id != excludeCustomerId.Value),
            cancellationToken);
    }

    public async Task<PagedResult<Customer>> GetPagedAsync(
        string? keyword,
        CustomerStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber),
                "Page number must be greater than or equal to 1.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                "Page size must be between 1 and 100.");
        }

        IQueryable<Customer> query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var searchTerm = keyword.Trim();

            query = query.Where(x =>
                x.CustomerCode.Contains(searchTerm)
                || x.FirstName.Contains(searchTerm)
                || x.LastName.Contains(searchTerm)
                || x.PhoneNumber.Contains(searchTerm)
                || (x.Email != null && x.Email.Contains(searchTerm)));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Customer>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        await _context.Customers.AddAsync(customer, cancellationToken);
    }

    public Task DeleteAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        _context.Customers.Remove(customer);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
