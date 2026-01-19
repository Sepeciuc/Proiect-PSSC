using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record UserId
{
    public Guid Value { get; }

    private UserId(Guid value) => Value = value;

    public static UserId NewId() => new(Guid.NewGuid());

    public static bool TryParse(string? input, out UserId? result)
    {
        result = null;
        if (!IsValid(input, out var guid))
            return false;

        result = new UserId(guid);
        return true;
    }

    public static bool TryParse(Guid input, out UserId? result)
    {
        result = null;
        if (input == Guid.Empty)
            return false;

        result = new UserId(input);
        return true;
    }

    public static UserId Parse(string input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidUserIdException(input);
        return result!;
    }

    public static UserId Parse(Guid input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidUserIdException(input.ToString());
        return result!;
    }

    private static bool IsValid(string? input, out Guid guid)
    {
        guid = Guid.Empty;
        return !string.IsNullOrWhiteSpace(input) &&
               Guid.TryParse(input, out guid) &&
               guid != Guid.Empty;
    }

    public override string ToString() => Value.ToString();
}