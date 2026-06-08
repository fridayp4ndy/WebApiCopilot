using System.Text.RegularExpressions;

namespace WebApiCopilot.Services;

public sealed class ValidationService
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    public ValidationResult ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return new ValidationResult(false, "Email не может быть пустым.");
        }

        if (!EmailRegex.IsMatch(email))
        {
            return new ValidationResult(false, "Email должен быть в формате: [mail]@[domain].[region]");
        }

        return new ValidationResult(true, "OK");
    }

    public ValidationResult ValidateFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            return new ValidationResult(false, "Имя не может быть пустым.");
        }

        if (firstName.Length < 2)
        {
            return new ValidationResult(false, "Имя должно содержать минимум 2 символа.");
        }

        return new ValidationResult(true, "OK");
    }

    public ValidationResult ValidateLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
        {
            return new ValidationResult(false, "Фамилия не может быть пустой.");
        }

        if (lastName.Length < 2)
        {
            return new ValidationResult(false, "Фамилия должна содержать минимум 2 символа.");
        }

        return new ValidationResult(true, "OK");
    }

    public ValidationResult ValidateRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return new ValidationResult(false, "Роль не может быть пустой.");
        }

        var validRoles = new[] { "HR", "IT", "Manager", "Developer", "Admin" };
        if (!validRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            return new ValidationResult(false, $"Роль должна быть одной из: {string.Join(", ", validRoles)}");
        }

        return new ValidationResult(true, "OK");
    }
}

public sealed record ValidationResult(bool IsValid, string Message);
