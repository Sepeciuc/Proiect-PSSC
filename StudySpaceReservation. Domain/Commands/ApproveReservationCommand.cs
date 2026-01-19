using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record ApproveReservationCommand(
    ReservationId ReservationId,
    UserId ApprovedBy
);