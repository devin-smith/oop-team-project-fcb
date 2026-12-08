using System.Text.RegularExpressions;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Field-by-field input checks with friendly, plain-language messages. Every service that accepts typed
/// input (AccountService, OrderService) calls these, so the same rule is never written twice and a form
/// can never skip it.
/// </summary>
public static class ValidationService
{
    private static readonly Regex NamePattern = new(@"^[A-Za-z][A-Za-z '\-.]*$");
    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public static ServiceResult ValidateName(string? name)
    {
        string text = (name ?? "").Trim();
        if (text.Length == 0)
            return ServiceResult.Fail("Please enter your name.");
        if (text.Length < 2 || text.Length > 60)
            return ServiceResult.Fail("Your name should be between 2 and 60 characters.");
        if (!NamePattern.IsMatch(text))
            return ServiceResult.Fail("Names can only use letters, spaces, hyphens, and apostrophes.");
        return ServiceResult.Ok();
    }

    public static ServiceResult ValidatePhone(string? phone)
    {
        string digits = DigitsOnly(phone);
        if (digits.Length != 10)
            return ServiceResult.Fail("Please enter a 10-digit phone number, such as 501-555-0123.");
        return ServiceResult.Ok();
    }

    public static ServiceResult ValidateEmail(string? email)
    {
        string text = (email ?? "").Trim();
        if (text.Length == 0)
            return ServiceResult.Fail("Please enter your email address.");
        if (text.Length > 100 || !EmailPattern.IsMatch(text))
            return ServiceResult.Fail("Please enter a valid email address, such as name@example.com.");
        return ServiceResult.Ok();
    }

    public static ServiceResult ValidatePassword(string? password)
    {
        string text = password ?? "";
        if (text.Length < 8 || !text.Any(char.IsDigit))
            return ServiceResult.Fail("Passwords need at least 8 characters and at least one number.");
        return ServiceResult.Ok();
    }

    public static ServiceResult ValidateNotes(string? notes)
    {
        if ((notes ?? "").Trim().Length > 300)
            return ServiceResult.Fail("Notes can be at most 300 characters.");
        return ServiceResult.Ok();
    }

    /// <summary>Phone numbers are stored as 501-555-0123 whatever the customer typed.</summary>
    public static string FormatPhone(string? phone)
    {
        string digits = DigitsOnly(phone);
        return digits.Length == 10 ? $"{digits[..3]}-{digits[3..6]}-{digits[6..]}" : (phone ?? "").Trim();
    }

    private static string DigitsOnly(string? text) => new string((text ?? "").Where(char.IsDigit).ToArray());
}
