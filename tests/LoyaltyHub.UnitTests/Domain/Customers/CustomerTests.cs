
using LoyaltyHub.Domain.Entities;
using LoyaltyHub.Domain.Enums;

namespace LoyaltyHub.UnitTests.Domain.Customers;

public class CustomerTests
{
    private static Customer CreateValidCustomer() =>
        Customer.Create(
            customerCode: "CUS001",
            firstName: "Nguyen",
            lastName: "Van A",
            email: "customer@example.com",
            phoneNumber: "0987654321");

    [Fact]
    public void Create_ValidData_ShouldCreateCustomer()
    {
        // Act
        var customer = CreateValidCustomer();

        // Assert
        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("CUS001", customer.CustomerCode);
        Assert.Equal("Nguyen", customer.FirstName);
        Assert.Equal("Van A", customer.LastName);
        Assert.Equal("customer@example.com", customer.Email);
        Assert.Equal("0987654321", customer.PhoneNumber);
        Assert.Equal(CustomerStatus.Active, customer.Status);
        Assert.Null(customer.UpdatedAtUtc);
    }

    [Fact]
    public void Create_ShouldTrimInputValues()
    {
        // Act
        var customer = Customer.Create(
            " CUS001 ",
            " Nguyen ",
            " Van A ",
            " customer@example.com ",
            " 0987654321 ");

        // Assert
        Assert.Equal("CUS001", customer.CustomerCode);
        Assert.Equal("Nguyen", customer.FirstName);
        Assert.Equal("Van A", customer.LastName);
        Assert.Equal("customer@example.com", customer.Email);
        Assert.Equal("0987654321", customer.PhoneNumber);
    }

    [Fact]
    public void Create_Email_ShouldNormalizeToLowercase()
    {
        // Act
        var customer = Customer.Create(
            "CUS001",
            "Nguyen",
            "Van A",
            "CUSTOMER@EXAMPLE.COM",
            "0987654321");

        // Assert
        Assert.Equal("customer@example.com", customer.Email);
    }

    [Fact]
    public void Create_NullOptionalFields_ShouldCreateCustomer()
    {
        // Act
        var customer = Customer.Create(
            "CUS001",
            "Nguyen",
            "Van A",
            null,
            "0987654321");

        // Assert
        Assert.Null(customer.Email);
        Assert.Null(customer.DateOfBirth);
        Assert.Null(customer.Gender);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyCustomerCode_ShouldThrowException(
        string customerCode)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(
                customerCode,
                "Nguyen",
                "Van A",
                null,
                "0987654321"));
    }

    [Fact]
    public void Create_CustomerCodeExceedsMaxLength_ShouldThrowException()
    {
        // Arrange
        var customerCode = new string('A', 31);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(
                customerCode,
                "Nguyen",
                "Van A",
                null,
                "0987654321"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyFirstName_ShouldThrowException(
        string firstName)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(
                "CUS001",
                firstName,
                "Van A",
                null,
                "0987654321"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyLastName_ShouldThrowException(
        string lastName)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(
                "CUS001",
                "Nguyen",
                lastName,
                null,
                "0987654321"));
    }

    [Fact]
    public void Create_InvalidEmail_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(
                "CUS001",
                "Nguyen",
                "Van A",
                "invalid-email",
                "0987654321"));
    }

    [Fact]
    public void Create_FutureDateOfBirth_ShouldThrowException()
    {
        // Arrange
        var futureDate = DateOnly.FromDateTime(
            DateTime.UtcNow.AddDays(1));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(
                "CUS001",
                "Nguyen",
                "Van A",
                null,
                "0987654321",
                futureDate));
    }

    [Fact]
    public void Create_InvalidGender_ShouldThrowException()
    {
        // Arrange
        var invalidGender = (Gender)999;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Customer.Create(
                "CUS001",
                "Nguyen",
                "Van A",
                null,
                "0987654321",
                gender: invalidGender));
    }



    [Fact]
    public void UpdateProfile_InvalidDateOfBirth_ShouldNotModifyCustomer()
    {
        // Arrange
        var customer = CreateValidCustomer();

        var originalFirstName = customer.FirstName;
        var originalLastName = customer.LastName;
        var originalEmail = customer.Email;
        var originalPhoneNumber = customer.PhoneNumber;

        var futureDate = DateOnly.FromDateTime(
            DateTime.UtcNow.AddDays(1));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            customer.UpdateProfile(
                "Tran",
                "Van B",
                "new@example.com",
                "0912345678",
                futureDate,
                Gender.Male));

        // Entity must remain unchanged
        Assert.Equal(originalFirstName, customer.FirstName);
        Assert.Equal(originalLastName, customer.LastName);
        Assert.Equal(originalEmail, customer.Email);
        Assert.Equal(originalPhoneNumber, customer.PhoneNumber);

        Assert.Null(customer.DateOfBirth);
        Assert.Null(customer.Gender);
        Assert.Null(customer.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateProfile_InvalidGender_ShouldNotModifyCustomer()
    {
        // Arrange
        var customer = CreateValidCustomer();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            customer.UpdateProfile(
                "Tran",
                "Van B",
                "new@example.com",
                "0912345678",
                new DateOnly(1998, 5, 20),
                (Gender)999));

        // Assert
        Assert.Equal("Nguyen", customer.FirstName);
        Assert.Equal("Van A", customer.LastName);
        Assert.Equal("customer@example.com", customer.Email);
        Assert.Equal("0987654321", customer.PhoneNumber);

        Assert.Null(customer.DateOfBirth);
        Assert.Null(customer.Gender);
        Assert.Null(customer.UpdatedAtUtc);
    }


    [Fact]
    public void UpdateProfile_ValidData_ShouldUpdateCustomer()
    {
        // Arrange
        var customer = CreateValidCustomer();

        // Act
        customer.UpdateProfile(
            "Tran",
            "Van B",
            "NEW@EXAMPLE.COM",
            "0912345678",
            new DateOnly(1998, 5, 20),
            Gender.Male);

        // Assert
        Assert.Equal("Tran", customer.FirstName);
        Assert.Equal("Van B", customer.LastName);
        Assert.Equal("new@example.com", customer.Email);
        Assert.Equal("0912345678", customer.PhoneNumber);
        Assert.Equal(new DateOnly(1998, 5, 20), customer.DateOfBirth);
        Assert.Equal(Gender.Male, customer.Gender);
        Assert.NotNull(customer.UpdatedAtUtc);
    }

    [Fact]
    public void ChangeStatus_ValidStatus_ShouldUpdateStatus()
    {
        // Arrange
        var customer = CreateValidCustomer();

        // Act
        customer.ChangeStatus(CustomerStatus.Inactive);

        // Assert
        Assert.Equal(CustomerStatus.Inactive, customer.Status);
        Assert.NotNull(customer.UpdatedAtUtc);
    }

    [Fact]
    public void ChangeStatus_SameStatus_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var customer = CreateValidCustomer();

        // Act
        customer.ChangeStatus(CustomerStatus.Active);

        // Assert
        Assert.Equal(CustomerStatus.Active, customer.Status);
        Assert.Null(customer.UpdatedAtUtc);
    }

    [Fact]
    public void ChangeStatus_InvalidStatus_ShouldThrowException()
    {
        // Arrange
        var customer = CreateValidCustomer();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            customer.ChangeStatus((CustomerStatus)999));

        Assert.Equal(CustomerStatus.Active, customer.Status);
    }
}
