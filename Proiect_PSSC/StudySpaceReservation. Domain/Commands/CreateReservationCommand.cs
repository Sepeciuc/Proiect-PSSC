using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Commands;

public record CreateReservationCommand(
    UserId UserId,
    SpaceId SpaceId,
    DateTime StartTime,
    DateTime EndTime,
    IReadOnlyCollection<EquipmentId> EquipmentIds
);