using LoyaltyHub.Domain.Common;
using LoyaltyHub.Domain.Enums;

namespace LoyaltyHub.Domain.Entities;

public class Customer : BaseEntity
{
    public string CustomerCode { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public string PhoneNumber { get; private set; } = string.Empty;

    public DateOnly? DateOfBirth { get; private set; }

    public Gender? Gender { get; private set; }

    public CustomerStatus Status { get; private set; }

    // EF Core constructor
    private Customer()
    {
    }

    private Customer(
        string customerCode,
        string firstName,
        string lastName,
        string? email,
        string phoneNumber,
        DateOnly? dateOfBirth,
        Gender? gender)
    {
        CustomerCode = NormalizeRequired(customerCode, nameof(customerCode), 30);
        FirstName = NormalizeRequired(firstName, nameof(firstName), 100);
        LastName = NormalizeRequired(lastName, nameof(lastName), 100);
        Email = NormalizeEmail(email);
        PhoneNumber = NormalizeRequired(phoneNumber, nameof(phoneNumber), 30);

        ValidateDateOfBirth(dateOfBirth);
        ValidateGender(gender);

        DateOfBirth = dateOfBirth;
        Gender = gender;
        Status = CustomerStatus.Active;
    }

    public static Customer Create(
        string customerCode,
        string firstName,
        string lastName,
        string? email,
        string phoneNumber,
        DateOnly? dateOfBirth = null,
        Gender? gender = null)
    {
        return new Customer(
            customerCode,
            firstName,
            lastName,
            email,
            phoneNumber,
            dateOfBirth,
            gender);
    }

    public void UpdateProfile(
        string firstName,
        string lastName,
        string? email,
        string phoneNumber,
        DateOnly? dateOfBirth,
        Gender? gender)
    {
        // Step 1: Normalize input values
        var normalizedFirstName =
            NormalizeRequired(firstName, nameof(firstName), 100);

        var normalizedLastName =
            NormalizeRequired(lastName, nameof(lastName), 100);

        var normalizedEmail = NormalizeEmail(email);

        var normalizedPhoneNumber =
            NormalizeRequired(phoneNumber, nameof(phoneNumber), 30);

        // Step 2: Validate all business rules
        ValidateDateOfBirth(dateOfBirth);
        ValidateGender(gender);

        // Step 3: Update entity only after all validations pass
        FirstName = normalizedFirstName;
        LastName = normalizedLastName;
        Email = normalizedEmail;
        PhoneNumber = normalizedPhoneNumber;
        DateOfBirth = dateOfBirth;
        Gender = gender;

        MarkAsUpdated();
    }


    private static void ValidateGender(Gender? gender)
    {
        if (gender.HasValue && !Enum.IsDefined(gender.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(gender),
                "Gender is invalid.");
        }
    }

    public void ChangeStatus(CustomerStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status),
                "Customer status is invalid.");
        }

        if (Status == status)
        {
            return;
        }

        Status = status;
        MarkAsUpdated();
    }

    private static string NormalizeRequired(
        string? value,
        string propertyName,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                $"{propertyName} is required.",
                propertyName);
        }

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"{propertyName} cannot exceed {maxLength} characters.",
                propertyName);
        }

        return normalized;
    }

    private static string? NormalizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var normalized = email.Trim().ToLowerInvariant();

        if (normalized.Length > 254)
        {
            throw new ArgumentException(
                "Email cannot exceed 254 characters.",
                nameof(email));
        }

        if (!System.Net.Mail.MailAddress.TryCreate(
                normalized,
                out var address)
            || !string.Equals(
                address.Address,
                normalized,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Email format is invalid.",
                nameof(email));
        }

        return normalized;
    }

    private static void ValidateDateOfBirth(DateOnly? dateOfBirth)
    {
        if (dateOfBirth.HasValue &&
            dateOfBirth.Value > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ArgumentException(
                "Date of birth cannot be in the future.",
                nameof(dateOfBirth));
        }
    }
}