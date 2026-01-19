using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record Duration
{
    private const int MaxMinutes = 480; // 8 hours

    public int Minutes { get; }
    public TimeSpan AsTimeSpan => TimeSpan.FromMinutes(Minutes);

    private Duration(int minutes) => Minutes = minutes;

    public static bool TryParse(int minutes, out Duration? result)
    {
        result = null;
        if (!IsValid(minutes))
            return false;

        result = new Duration(minutes);
        return true;
    }

    public static Duration Parse(int minutes)
    {
        if (!TryParse(minutes, out var result))
            throw new InvalidDurationException(minutes);
        return result!;
    }

    public static Duration FromHours(double hours)
    {
        return Parse((int)(hours * 60));
    }

    private static bool IsValid(int minutes)
    {
        return minutes > 0 && minutes <= MaxMinutes;
    }

    public bool ExceedsLimit(int limitMinutes) => Minutes > limitMinutes;

    public override string ToString() => $"{Minutes} minutes";
}