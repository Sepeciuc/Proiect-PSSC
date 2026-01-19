using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Reservation;

namespace StudySpaceReservation.Domain.Workflows;

public class CancelReservationWorkflow : IWorkflow<CancelReservationCommand, IReservationEvent>
{
    private readonly CancelReservationDependencies _dependencies;

    public CancelReservationWorkflow(CancelReservationDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReservationEvent Execute(CancelReservationCommand command)
    {
        // 1. Get existing reservation
        var reservation = _dependencies.GetReservation(command.ReservationId);

        if (reservation == null)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "Reservation not found" }
            );
        }

        // 2. Verify the user owns this reservation or is admin
        var reservationUserId = GetReservationUserId(reservation);
        if (reservationUserId != command.UserId)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "You can only cancel your own reservations" }
            );
        }

        // 3. Check if cancellation is allowed
        if (reservation is Reservation.CheckedInReservation or
            Reservation.CompletedReservation or
            Reservation.CancelledReservation or
            Reservation.NoShowReservation)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "This reservation cannot be cancelled" }
            );
        }

        // 4. Apply cancel operation
        var cancelOperation = new CancelReservationOperation(DateTime.UtcNow, command.Reason);
        var result = cancelOperation.Transform(reservation);

        // 5. Convert to event
        return result.ToEvent();
    }

    private static ValueObjects.UserId GetReservationUserId(IReservation reservation)
    {
        return reservation switch
        {
            Reservation.UnvalidatedReservation r => r.UserId,
            Reservation.ValidatedReservation r => r.UserId,
            Reservation.PendingApprovalReservation r => r.UserId,
            Reservation.ConfirmedReservation r => r.UserId,
            Reservation.CheckedInReservation r => r.UserId,
            Reservation.CompletedReservation r => r.UserId,
            Reservation.CancelledReservation r => r.UserId,
            Reservation.NoShowReservation r => r.UserId,
            Reservation.InvalidReservation r => r.UserId,
            _ => throw new InvalidOperationException("Unknown reservation type")
        };
    }
}