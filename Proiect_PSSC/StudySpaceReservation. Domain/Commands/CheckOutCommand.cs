using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record CheckOutCommand(
    ReservationId ReservationId,
    UserId UserId,
    DateTime CheckOutTime
);