using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record CheckInCommand(
    ReservationId ReservationId,
    UserId UserId,
    DateTime CheckInTime
);