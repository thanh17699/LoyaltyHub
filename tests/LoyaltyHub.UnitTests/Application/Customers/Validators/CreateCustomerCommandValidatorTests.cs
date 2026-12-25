using FluentValidation;
using LoyaltyHub.Application.Customers.Commands.CreateCustomer;
using Xunit;

namespace LoyaltyHub.UnitTests.Application.Customers.Validators;

public class CreateCustomerCommandValidatorTests
{
    private readonly CreateCustomerCommandValidator _validator = new();

    private static CreateCustomerCommand CreateValidCommand() =>
        new(
            CustomerCode: "CUS001",
            FirstName: "Nguyen",
            LastName: "Van A",
            Email: "customer@example.com",
            PhoneNumber: "0987654321",
            DateOfBirth: null,
            Gender: null);

    [Fact]
    public void Validate_ValidCommand_ShouldNotHaveErrors()
    {
        var result = _validator.Validate(CreateValidCommand());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyCustomerCode_ShouldHaveError(string customerCode)
    {
        var command = CreateValidCommand() with { CustomerCode = customerCode };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "CustomerCode");
    }

    [Fact]
    public void Validate_CustomerCodeExceedsMaxLength_ShouldHaveError()
    {
        var command = CreateValidCommand() with
        {
            CustomerCode = new string('A', 31)
        };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "CustomerCode");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyFirstName_ShouldHaveError(string firstName)
    {
        var command = CreateValidCommand() with { FirstName = firstName };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "FirstName");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyLastName_ShouldHaveError(string lastName)
    {
        var command = CreateValidCommand() with { LastName = lastName };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "LastName");
    }

    [Fact]
    public void Validate_InvalidEmail_ShouldHaveError()
    {
        var command = CreateValidCommand() with { Email = "invalid-email" };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "Email");
    }

    [Fact]
    public void Validate_EmailExceedsMaxLength_ShouldHaveError()
    {
        var command = CreateValidCommand() with
        {
            Email = $"{new string('a', 250)}@example.com"
        };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "Email");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyPhoneNumber_ShouldHaveError(string phoneNumber)
    {
        var command = CreateValidCommand() with { PhoneNumber = phoneNumber };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "PhoneNumber");
    }

    [Fact]
    public void Validate_PhoneNumberExceedsMaxLength_ShouldHaveError()
    {
        var command = CreateValidCommand() with
        {
            PhoneNumber = new string('1', 31)
        };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "PhoneNumber");
    }

    [Fact]
    public void Validate_FutureDateOfBirth_ShouldHaveError()
    {
        var command = CreateValidCommand() with
        {
            DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1))
        };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "DateOfBirth");
    }

    [Fact]
    public void Validate_InvalidGender_ShouldHaveError()
    {
        var command = CreateValidCommand() with
        {
            Gender = (LoyaltyHub.Domain.Enums.Gender)999
        };

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "Gender");
    }

    [Fact]
    public void Validate_NullOptionalFields_ShouldNotHaveErrors()
    {
        var command = CreateValidCommand() with
        {
            Email = null,
            DateOfBirth = null,
            Gender = null
        };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }
}
