using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record EquipmentId
{
    public Guid Value { get; }

    private EquipmentId(Guid value) => Value = value;

    public static EquipmentId NewId() => new(Guid.NewGuid());

    public static bool TryParse(string? input, out EquipmentId? result)
    {
        result = null;
        if (!IsValid(input, out var guid))
            return false;

        result = new EquipmentId(guid);
        return true;
    }

    public static bool TryParse(Guid input, out EquipmentId? result)
    {
        result = null;
        if (input == Guid.Empty)
            return false;

        result = new EquipmentId(input);
        return true;
    }

    public static EquipmentId Parse(string input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidEquipmentIdException(input);
        return result!;
    }

    public static EquipmentId Parse(Guid input)
    {
        if (!TryParse(input, out var result))
            throw new InvalidEquipmentIdException(input.ToString());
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