using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record CancelReservationCommand(
    ReservationId ReservationId,
    UserId UserId,
    string Reason
);