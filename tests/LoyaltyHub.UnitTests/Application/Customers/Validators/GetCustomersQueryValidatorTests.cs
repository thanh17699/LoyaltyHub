using LoyaltyHub.Application.Customers.Queries.GetCustomers;
using LoyaltyHub.Domain.Enums;
using Xunit;

namespace LoyaltyHub.UnitTests.Application.Customers.Validators;

public class GetCustomersQueryValidatorTests
{
    private readonly GetCustomersQueryValidator _validator = new();

    private static GetCustomersQuery CreateValidQuery() =>
        new(
            Keyword: null,
            Status: null,
            PageNumber: 1,
            PageSize: 10);

    [Fact]
    public void Validate_ValidQuery_ShouldNotHaveErrors()
    {
        var result = _validator.Validate(CreateValidQuery());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_InvalidPageNumber_ShouldHaveError(int pageNumber)
    {
        var query = CreateValidQuery() with { PageNumber = pageNumber };

        var result = _validator.Validate(query);

        Assert.Contains(result.Errors, x => x.PropertyName == "PageNumber");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Validate_InvalidPageSize_ShouldHaveError(int pageSize)
    {
        var query = CreateValidQuery() with { PageSize = pageSize };

        var result = _validator.Validate(query);

        Assert.Contains(result.Errors, x => x.PropertyName == "PageSize");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void Validate_AllowedPageSizes_ShouldBeValid(int pageSize)
    {
        var query = CreateValidQuery() with { PageSize = pageSize };

        var result = _validator.Validate(query);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_InvalidStatus_ShouldHaveError()
    {
        var query = CreateValidQuery() with
        {
            Status = (CustomerStatus)999
        };

        var result = _validator.Validate(query);

        Assert.Contains(result.Errors, x => x.PropertyName == "Status");
    }

    [Theory]
    [InlineData(CustomerStatus.Active)]
    [InlineData(CustomerStatus.Inactive)]
    [InlineData(CustomerStatus.Blocked)]
    public void Validate_DefinedStatus_ShouldBeValid(CustomerStatus status)
    {
        var query = CreateValidQuery() with { Status = status };

        var result = _validator.Validate(query);

        Assert.True(result.IsValid);
    }
}
