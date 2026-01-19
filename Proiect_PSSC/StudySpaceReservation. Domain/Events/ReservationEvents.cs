using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Events;

public static class ReservationEvents
{
    // Success Events
    public record ReservationCreatedEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        ConfirmationCode ConfirmationCode,
        DateTime CreatedAt
    ) : IReservationEvent;

    public record ReservationPendingApprovalEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        TimeSlot TimeSlot,
        DateTime CreatedAt
    ) : IReservationEvent;

    public record ReservationApprovedEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        ConfirmationCode ConfirmationCode,
        UserId ApprovedBy,
        DateTime ApprovedAt
    ) : IReservationEvent;

    public record ReservationRejectedEvent(
        ReservationId ReservationId,
        UserId UserId,
        string Reason,
        UserId RejectedBy,
        DateTime RejectedAt
    ) : IReservationEvent;

    public record ReservationCheckedInEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        DateTime CheckedInAt
    ) : IReservationEvent;

    public record ReservationCheckedOutEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        Duration ActualDuration,
        DateTime CheckedOutAt
    ) : IReservationEvent;

    public record ReservationCompletedEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        Duration ActualDuration,
        DateTime CompletedAt
    ) : IReservationEvent;

    public record ReservationCancelledEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        string Reason,
        bool IsLateCancellation,
        DateTime CancelledAt
    ) : IReservationEvent;

    public record ReservationNoShowEvent(
        ReservationId ReservationId,
        UserId UserId,
        SpaceId SpaceId,
        DateTime MarkedAt
    ) : IReservationEvent;

    // Failure Events
    public record ReservationFailedEvent(
        ReservationId ReservationId,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IReservationEvent;

    public record ReservationValidationFailedEvent(
        ReservationId ReservationId,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IReservationEvent;

    public record CheckInFailedEvent(
        ReservationId ReservationId,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IReservationEvent;

    public record CheckOutFailedEvent(
        ReservationId ReservationId,
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IReservationEvent;
}