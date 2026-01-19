namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record ConfirmationCode
{
    public string Value { get; }

    private ConfirmationCode(string value) => Value = value;

    public static ConfirmationCode Generate()
    {
        var code = $"RES-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        return new ConfirmationCode(code);
    }

    public static bool TryParse(string? input, out ConfirmationCode? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        result = new ConfirmationCode(input);
        return true;
    }

    public override string ToString() => Value;
}