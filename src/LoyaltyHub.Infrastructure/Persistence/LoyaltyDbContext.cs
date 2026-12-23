
using LoyaltyHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyHub.Infrastructure.Persistence;

public class LoyaltyDbContext : DbContext
{
    public LoyaltyDbContext(
        DbContextOptions<LoyaltyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(LoyaltyDbContext).Assembly);
    }
}

