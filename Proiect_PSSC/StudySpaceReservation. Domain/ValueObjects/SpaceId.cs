using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record SpaceId
{
    public Guid Value { get; }

    private SpaceId(Guid value) => Value = value;

    public static SpaceId NewId() => new(Guid.NewGuid());

    public static bool TryParse(string? input, out SpaceId? result)
    {
        result = null;
        if (!IsValid(input, out var guid))
            return false;

        result = new SpaceId(guid);
        return true;
    }

    public static bool TryParse(Guid input, out SpaceId? result)
    {
        result = null;
        if (input == Guid.Empty)
            return false;

        result = new SpaceId(input);
        return true;
    }

    public static SpaceId Parse(string input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidSpaceIdException(input);
        return result!;
    }

    public static SpaceId Parse(Guid input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidSpaceIdException(input.ToString());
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