using FluentValidation;
using LoyaltyHub.Application.Common.Behaviors;
using MediatR;
using Xunit;

namespace LoyaltyHub.UnitTests.Application.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_InvalidRequest_ShouldThrowValidationException()
    {
        // Arrange
        var validator = new TestRequestValidator();

        var behavior = new ValidationBehavior<TestRequest, string>(
            new IValidator<TestRequest>[] { validator });

        var request = new TestRequest("");

        var handlerCalled = false;

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => behavior.Handle(
                request,
                _ =>
                {
                    handlerCalled = true;
                    return Task.FromResult("Handled");
                },
                CancellationToken.None));

        // Assert
        Assert.False(handlerCalled);
        Assert.Contains(exception.Errors, x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task Handle_ValidRequest_ShouldCallNextHandler()
    {
        // Arrange
        var validator = new TestRequestValidator();

        var behavior = new ValidationBehavior<TestRequest, string>(
            new IValidator<TestRequest>[] { validator });

        var request = new TestRequest("Customer");

        var handlerCalled = false;

        // Act
        var result = await behavior.Handle(
            request,
            _ =>
            {
                handlerCalled = true;
                return Task.FromResult("Handled");
            },
            CancellationToken.None);

        // Assert
        Assert.True(handlerCalled);
        Assert.Equal("Handled", result);
    }

    [Fact]
    public async Task Handle_NoValidators_ShouldCallNextHandler()
    {
        // Arrange
        var behavior = new ValidationBehavior<TestRequest, string>(
            Enumerable.Empty<IValidator<TestRequest>>());

        var request = new TestRequest("Customer");

        // Act
        var result = await behavior.Handle(
            request,
            _ => Task.FromResult("Handled"),
            CancellationToken.None);

        // Assert
        Assert.Equal("Handled", result);
    }

    private sealed record TestRequest(string Name) : IRequest<string>;

    private sealed class TestRequestValidator : AbstractValidator<TestRequest>
    {
        public TestRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.");
        }
    }
}
