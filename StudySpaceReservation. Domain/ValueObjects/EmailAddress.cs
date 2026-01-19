using System.Text.RegularExpressions;
using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed partial record EmailAddress
{
    public string Value { get; }

    private EmailAddress(string value) => Value = value.ToLowerInvariant();

    public static bool TryParse(string? input, out EmailAddress? result)
    {
        result = null;
        if (!IsValid(input))
            return false;

        result = new EmailAddress(input!);
        return true;
    }

    public static EmailAddress Parse(string input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidEmailException(input);
        return result!;
    }

    private static bool IsValid(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        return EmailRegex().IsMatch(input);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    public override string ToString() => Value;
}