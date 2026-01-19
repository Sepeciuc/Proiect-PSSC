using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Reservation;

namespace StudySpaceReservation.Domain.Workflows;

public class CheckInWorkflow : IWorkflow<CheckInCommand, IReservationEvent>
{
    private readonly CheckInDependencies _dependencies;

    public CheckInWorkflow(CheckInDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReservationEvent Execute(CheckInCommand command)
    {
        // 1. Get existing reservation
        var reservation = _dependencies.GetReservation(command.ReservationId);

        if (reservation == null)
        {
            return new ReservationEvents.CheckInFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "Reservation not found" }
            );
        }

        // 2. Verify reservation is confirmed
        if (reservation is not Reservation.ConfirmedReservation)
        {
            return new ReservationEvents.CheckInFailedEvent(
                command.ReservationId,
                command.UserId,
                new[] { "Only confirmed reservations can be checked in" }
            );
        }

        // 3. Apply check-in operation
        var checkInOperation = new CheckInOperation(command.CheckInTime);
        var result = checkInOperation.Transform(reservation);

        // 4. Convert to event
        if (result is Reservation.InvalidReservation invalid)
        {
            return new ReservationEvents.CheckInFailedEvent(
                command.ReservationId,
                command.UserId,
                invalid.Reasons
            );
        }

        return result.ToEvent();
    }
}