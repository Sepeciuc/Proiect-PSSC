using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Events;

public static class PenaltyEvents
{
    // Success Events
    public record PenaltyAppliedEvent(
        PenaltyId PenaltyId,
        UserId UserId,
        PenaltyType Type,
        string Reason,
        DateTime StartDate,
        DateTime EndDate
    ) : IPenaltyEvent;

    public record PenaltyExpiredEvent(
        PenaltyId PenaltyId,
        UserId UserId,
        DateTime ExpiredAt
    ) : IPenaltyEvent;

    public record UserBlockedEvent(
        UserId UserId,
        DateTime BlockedUntil,
        string Reason,
        int NoShowCount
    ) : IPenaltyEvent;

    public record UserUnblockedEvent(
        UserId UserId,
        DateTime UnblockedAt
    ) : IPenaltyEvent;

    // Failure Events
    public record PenaltyFailedEvent(
        PenaltyId PenaltyId,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IPenaltyEvent;
}