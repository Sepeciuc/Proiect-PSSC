using StudySpaceReservation.Domain.Exceptions;

namespace StudySpaceReservation.Domain.ValueObjects;

public sealed record TimeSlot
{
    public DateTime StartTime { get; }
    public DateTime EndTime { get; }
    public Duration Duration { get; }

    private TimeSlot(DateTime startTime, DateTime endTime, Duration duration)
    {
        StartTime = startTime;
        EndTime = endTime;
        Duration = duration;
    }

    public static bool TryCreate(DateTime startTime, DateTime endTime, out TimeSlot? result)
    {
        result = null;

        if (!IsValid(startTime, endTime, out var reasons))
            return false;

        var durationMinutes = (int)(endTime - startTime).TotalMinutes;
        if (!Duration.TryParse(durationMinutes, out var duration))
            return false;

        result = new TimeSlot(startTime, endTime, duration!);
        return true;
    }

    public static bool TryCreate(DateTime startTime, Duration duration, out TimeSlot? result)
    {
        var endTime = startTime.Add(duration.AsTimeSpan);
        return TryCreate(startTime, endTime, out result);
    }

    public static TimeSlot Create(DateTime startTime, DateTime endTime)
    {
        if (!TryCreate(startTime, endTime, out var result))
        {
            IsValid(startTime, endTime, out var reasons);
            throw new InvalidTimeSlotException(string.Join(", ", reasons));
        }
        return result!;
    }

    public static TimeSlot Create(DateTime startTime, Duration duration)
    {
        var endTime = startTime.Add(duration.AsTimeSpan);
        return Create(startTime, endTime);
    }

    private static bool IsValid(DateTime startTime, DateTime endTime, out List<string> reasons)
    {
        reasons = new List<string>();

        if (endTime <= startTime)
            reasons.Add("End time must be after start time");

        if (startTime < DateTime.UtcNow.AddMinutes(-15))
            reasons.Add("Cannot create reservation in the past");

        if ((endTime - startTime).TotalMinutes > 480)
            reasons.Add("Duration cannot exceed 8 hours");

        return reasons.Count == 0;
    }

    public bool OverlapsWith(TimeSlot other)
    {
        return StartTime < other.EndTime && EndTime > other.StartTime;
    }

    public bool IsWithinCheckInWindow(DateTime currentTime)
    {
        var windowStart = StartTime.AddMinutes(-15);
        var windowEnd = StartTime.AddMinutes(15);
        return currentTime >= windowStart && currentTime <= windowEnd;
    }

    public bool HasStarted(DateTime currentTime) => currentTime >= StartTime;

    public bool HasEnded(DateTime currentTime) => currentTime >= EndTime;

    public override string ToString() => $"{StartTime:yyyy-MM-dd HH: mm} - {EndTime:HH:mm}";
}