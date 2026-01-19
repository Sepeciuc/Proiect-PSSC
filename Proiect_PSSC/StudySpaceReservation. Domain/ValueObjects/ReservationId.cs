using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record ReservationId
{
    public Guid Value { get; }

    private ReservationId(Guid value) => Value = value;

    public static ReservationId NewId() => new(Guid.NewGuid());

    public static bool TryParse(string? input, out ReservationId? result)
    {
        result = null;
        if (!IsValid(input, out var guid))
            return false;

        result = new ReservationId(guid);
        return true;
    }

    public static bool TryParse(Guid input, out ReservationId? result)
    {
        result = null;
        if (input == Guid.Empty)
            return false;

        result = new ReservationId(input);
        return true;
    }

    public static ReservationId Parse(string input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidReservationIdException(input);
        return result!;
    }

    public static ReservationId Parse(Guid input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidReservationIdException(input.ToString());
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