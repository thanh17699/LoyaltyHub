
using LoyaltyHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyHub.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(x => x.Id)
            .HasName("PK_customers");

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.CustomerCode)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasMaxLength(254)
            .IsRequired(false);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.DateOfBirth)
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(x => x.Gender)
            .HasConversion<int>()
            .IsRequired(false);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired(false);

        // CustomerCode phải duy nhất.
        builder.HasIndex(x => x.CustomerCode)
            .IsUnique()
            .HasDatabaseName("UX_customers_customer_code");

        // PhoneNumber phải duy nhất.
        builder.HasIndex(x => x.PhoneNumber)
            .IsUnique()
            .HasDatabaseName("UX_customers_phone_number");

        // Email có thể NULL, nhưng nếu có giá trị thì phải duy nhất.
        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("UX_customers_email");
    }
}
