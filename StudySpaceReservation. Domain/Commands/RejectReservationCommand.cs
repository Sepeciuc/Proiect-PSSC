using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record RejectReservationCommand(
    ReservationId ReservationId,
    UserId RejectedBy,
    string Reason
);