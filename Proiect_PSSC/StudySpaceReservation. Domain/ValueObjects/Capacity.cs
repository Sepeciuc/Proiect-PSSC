using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record Capacity
{
    private const int MinCapacity = 1;
    private const int MaxCapacity = 100;

    public int Value { get; }

    private Capacity(int value) => Value = value;

    public static bool TryParse(int value, out Capacity? result)
    {
        result = null;
        if (!IsValid(value))
            return false;

        result = new Capacity(value);
        return true;
    }

    public static Capacity Parse(int value)
    {
        if (!TryParse(value, out var result))
            throw new InvalidCapacityException(value);
        return result!;
    }

    private static bool IsValid(int value)
    {
        return value >= MinCapacity && value <= MaxCapacity;
    }

    public bool IsIndividual => Value == 1;
    public bool IsGroup => Value > 1;

    public override string ToString() => $"{Value} person(s)";
}