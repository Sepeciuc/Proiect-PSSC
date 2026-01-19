using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Reservation;

namespace StudySpaceReservation.Domain.Workflows;

public class CheckOutWorkflow : IWorkflow<CheckOutCommand, IReservationEvent>
{
    private readonly CheckOutDependencies _dependencies;

    public CheckOutWorkflow(CheckOutDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReservationEvent Execute(CheckOutCommand command)
    {
        // 1. Get existing reservation
        var reservation = _dependencies.GetReservation(command.ReservationId);

        if (reservation == null)
        {
            return new ReservationEvents.CheckOutFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "Reservation not found" }
            );
        }

        // 2. Verify reservation is checked in
        if (reservation is not Reservation.CheckedInReservation)
        {
            return new ReservationEvents.CheckOutFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "Only checked-in reservations can be checked out" }
            );
        }

        // 3. Apply check-out operation
        var checkOutOperation = new CheckOutOperation(command.CheckOutTime);
        var result = checkOutOperation.Transform(reservation);

        // 4. Convert to event
        if (result is Reservation.CompletedReservation completed)
        {
            return completed.ToCheckedOutEvent();
        }

        return result.ToEvent();
    }
}