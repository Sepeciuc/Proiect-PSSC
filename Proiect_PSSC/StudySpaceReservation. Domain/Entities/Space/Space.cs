using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.Space;

public static class Space
{
    public record UnvalidatedSpace(
        SpaceId Id,
        string Name,
        string Type,
        int Capacity,
        string? Location
    ) : ISpace;

    public record ValidatedSpace(
        SpaceId Id,
        string Name,
        SpaceType Type,
        Capacity Capacity,
        string? Location,
        bool IsAvailable,
        IReadOnlyCollection<EquipmentId> EquipmentIds
    ) : ISpace;

    public record AvailableSpace(
        SpaceId Id,
        string Name,
        SpaceType Type,
        Capacity Capacity,
        string? Location,
        IReadOnlyCollection<EquipmentId> EquipmentIds
    ) : ISpace;

    public record UnavailableSpace(
        SpaceId Id,
        string Name,
        SpaceType Type,
        Capacity Capacity,
        string? Location,
        string UnavailabilityReason
    ) : ISpace;

    public record InvalidSpace(
        SpaceId Id,
        IEnumerable<string> Reasons
    ) : ISpace;
}