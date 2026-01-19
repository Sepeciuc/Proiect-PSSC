using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.Penalty;

public static class Penalty
{
    public record UnvalidatedPenalty(
        PenaltyId Id,
        UserId UserId,
        string Type,
        string Reason,
        int DurationDays
    ) : IPenalty;

    public record ValidatedPenalty(
        PenaltyId Id,
        UserId UserId,
        PenaltyType Type,
        string Reason,
        int DurationDays,
        DateTime CreatedAt
    ) : IPenalty;

    public record ActivePenalty(
        PenaltyId Id,
        UserId UserId,
        PenaltyType Type,
        string Reason,
        DateTime StartDate,
        DateTime EndDate,
        DateTime CreatedAt
    ) : IPenalty;

    public record ExpiredPenalty(
        PenaltyId Id,
        UserId UserId,
        PenaltyType Type,
        string Reason,
        DateTime StartDate,
        DateTime EndDate,
        DateTime ExpiredAt
    ) : IPenalty;

    public record InvalidPenalty(
        PenaltyId Id,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IPenalty;
}