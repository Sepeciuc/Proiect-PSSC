using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record PenaltyId
{
    public Guid Value { get; }

    private PenaltyId(Guid value) => Value = value;

    public static PenaltyId NewId() => new(Guid.NewGuid());

    public static bool TryParse(string? input, out PenaltyId? result)
    {
        result = null;
        if (!IsValid(input, out var guid))
            return false;

        result = new PenaltyId(guid);
        return true;
    }

    public static bool TryParse(Guid input, out PenaltyId? result)
    {
        result = null;
        if (input == Guid.Empty)
            return false;

        result = new PenaltyId(input);
        return true;
    }

    public static PenaltyId Parse(string input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidPenaltyIdException(input);
        return result!;
    }

    public static PenaltyId Parse(Guid input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidPenaltyIdException(input.ToString());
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