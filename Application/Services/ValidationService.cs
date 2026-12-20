using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Application.Services;

public class ValidationService
{
    // Compiled once and reused for every request (better performance)
    private static readonly Regex PasswordRegex = new(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,100}$",
        RegexOptions.Compiled);

    private static readonly Regex PhoneRegex = new(
        @"^\+?[0-9]{8,15}$",
        RegexOptions.Compiled);

    public void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || !PasswordRegex.IsMatch(password))
            throw new ArgumentException(
                "Password must be 8-100 characters and include an uppercase letter, a lowercase letter, a number, and a special character.");
    }

    // Empty becomes null. Spaces and dashes are removed. Must be 8 to 15 digits, with an optional leading +.
    public string? CleanPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        string cleaned = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());

        if (!PhoneRegex.IsMatch(cleaned))
            throw new ArgumentException("Enter a valid phone number.");

        return cleaned;
    }

    // Empty becomes null. Otherwise it must be a path (/images/...) or a web address.
    public string? CleanImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        string cleaned = url.Trim();

        bool valid = cleaned.StartsWith("/")
            || cleaned.StartsWith("http://")
            || cleaned.StartsWith("https://");

        if (!valid)
            throw new ArgumentException("Image URL must start with / or http.");

        return cleaned;
    }
}
