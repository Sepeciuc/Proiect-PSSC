using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.Equipment;

public static class Equipment
{
    public record UnvalidatedEquipment(
        EquipmentId Id,
        string Name,
        string Type
    ) : IEquipment;

    public record ValidatedEquipment(
        EquipmentId Id,
        string Name,
        EquipmentType Type,
        bool IsAvailable
    ) : IEquipment;

    public record AvailableEquipment(
        EquipmentId Id,
        string Name,
        EquipmentType Type
    ) : IEquipment;

    public record ReservedEquipment(
        EquipmentId Id,
        string Name,
        EquipmentType Type,
        ReservationId ReservedBy
    ) : IEquipment;

    public record InvalidEquipment(
        EquipmentId Id,
        IEnumerable<string> Reasons
    ) : IEquipment;
}