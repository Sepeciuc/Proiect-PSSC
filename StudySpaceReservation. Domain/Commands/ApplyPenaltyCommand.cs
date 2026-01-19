using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record ApplyPenaltyCommand(
    UserId UserId,
    PenaltyType Type,
    string Reason,
    int DurationDays
);