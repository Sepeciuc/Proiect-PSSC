using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.Reservation;

public static class Reservation
{
    public record UnvalidatedReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        DateTime StartTime,
        DateTime EndTime,
        IReadOnlyCollection<EquipmentId> EquipmentIds
    ) : IReservation;

    public record ValidatedReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        IReadOnlyCollection<EquipmentId> EquipmentIds,
        bool RequiresApproval,
        DateTime CreatedAt
    ) : IReservation;

    public record PendingApprovalReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        IReadOnlyCollection<EquipmentId> EquipmentIds,
        DateTime CreatedAt
    ) : IReservation;

    public record ConfirmedReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        IReadOnlyCollection<EquipmentId> EquipmentIds,
        ConfirmationCode ConfirmationCode,
        DateTime CreatedAt,
        UserId? ApprovedBy,
        DateTime? ApprovedAt
    ) : IReservation;

    public record CheckedInReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        IReadOnlyCollection<EquipmentId> EquipmentIds,
        ConfirmationCode ConfirmationCode,
        DateTime CheckedInAt
    ) : IReservation;

    public record CompletedReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        ConfirmationCode ConfirmationCode,
        DateTime CheckedInAt,
        DateTime CheckedOutAt,
        Duration ActualDuration
    ) : IReservation;

    public record CancelledReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        DateTime CancelledAt,
        string CancellationReason,
        bool IsLateCancellation
    ) : IReservation;

    public record NoShowReservation(
        ReservationId Id,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        DateTime MarkedAsNoShowAt
    ) : IReservation;

    public record InvalidReservation(
        ReservationId Id,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IReservation;
}