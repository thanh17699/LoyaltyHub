using LoyaltyHub.Application.Customers.Commands.ChangeCustomerStatus;
using LoyaltyHub.Domain.Enums;
using Xunit;

namespace LoyaltyHub.UnitTests.Application.Customers.Validators;

public class ChangeCustomerStatusCommandValidatorTests
{
    private readonly ChangeCustomerStatusCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_ShouldNotHaveErrors()
    {
        var command = new ChangeCustomerStatusCommand(
            Guid.NewGuid(),
            CustomerStatus.Active);

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyId_ShouldHaveError()
    {
        var command = new ChangeCustomerStatusCommand(
            Guid.Empty,
            CustomerStatus.Active);

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "Id");
    }

    [Fact]
    public void Validate_InvalidStatus_ShouldHaveError()
    {
        var command = new ChangeCustomerStatusCommand(
            Guid.NewGuid(),
            (CustomerStatus)999);

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, x => x.PropertyName == "Status");
    }

    [Theory]
    [InlineData(CustomerStatus.Active)]
    [InlineData(CustomerStatus.Inactive)]
    [InlineData(CustomerStatus.Blocked)]
    public void Validate_AllDefinedStatuses_ShouldBeValid(CustomerStatus status)
    {
        var command = new ChangeCustomerStatusCommand(Guid.NewGuid(), status);

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }
}
