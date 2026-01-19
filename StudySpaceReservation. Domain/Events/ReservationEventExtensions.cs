using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Events;

public static class ReservationEventExtensions
{
    public static IReservationEvent ToEvent(this IReservation reservation)
    {
        return reservation switch
        {
            Reservation.ConfirmedReservation confirmed => new ReservationEvents.ReservationCreatedEvent(
                confirmed.Id,
                confirmed.UserId,
                confirmed.SpaceId,
                confirmed.TimeSlot,
                confirmed.ConfirmationCode,
                confirmed.CreatedAt
            ),

            Reservation.PendingApprovalReservation pending => new ReservationEvents.ReservationPendingApprovalEvent(
                pending.Id,
                pending.UserId,
                pending.SpaceId,
                pending.TimeSlot,
                pending.CreatedAt
            ),

            Reservation.CheckedInReservation checkedIn => new ReservationEvents.ReservationCheckedInEvent(
                checkedIn.Id,
                checkedIn.UserId,
                checkedIn.SpaceId,
                checkedIn.CheckedInAt
            ),

            Reservation.CompletedReservation completed => new ReservationEvents.ReservationCompletedEvent(
                completed.Id,
                completed.UserId,
                completed.SpaceId,
                completed.ActualDuration,
                completed.CheckedOutAt
            ),

            Reservation.CancelledReservation cancelled => new ReservationEvents.ReservationCancelledEvent(
                cancelled.Id,
                cancelled.UserId,
                cancelled.SpaceId,
                cancelled.CancellationReason,
                cancelled.IsLateCancellation,
                cancelled.CancelledAt
            ),

            Reservation.NoShowReservation noShow => new ReservationEvents.ReservationNoShowEvent(
                noShow.Id,
                noShow.UserId,
                noShow.SpaceId,
                noShow.MarkedAsNoShowAt
            ),

            Reservation.InvalidReservation invalid => new ReservationEvents.ReservationFailedEvent(
                invalid.Id,
                invalid.UserId,
                invalid.Reasons
            ),

            _ => throw new InvalidOperationException($"Cannot convert {reservation.GetType().Name} to event")
        };
    }

    public static IReservationEvent ToApprovedEvent(
        this Reservation.ConfirmedReservation reservation,
        UserId approvedBy)
    {
        return new ReservationEvents.ReservationApprovedEvent(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.ConfirmationCode,
            approvedBy,
            reservation.ApprovedAt ?? DateTime.UtcNow
        );
    }

    public static IReservationEvent ToRejectedEvent(
        this Reservation.PendingApprovalReservation reservation,
        UserId rejectedBy,
        string reason)
    {
        return new ReservationEvents.ReservationRejectedEvent(
            reservation.Id,
            reservation.UserId,
            reason,
            rejectedBy,
            DateTime.UtcNow
        );
    }

    public static IReservationEvent ToCheckedOutEvent(this Reservation.CompletedReservation reservation)
    {
        return new ReservationEvents.ReservationCheckedOutEvent(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.ActualDuration,
            reservation.CheckedOutAt
        );
    }
}