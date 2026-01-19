using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Reservation;

namespace StudySpaceReservation.Domain.Workflows;

public class ApproveReservationWorkflow : IWorkflow<ApproveReservationCommand, IReservationEvent>
{
    private readonly ApproveReservationDependencies _dependencies;

    public ApproveReservationWorkflow(ApproveReservationDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReservationEvent Execute(ApproveReservationCommand command)
    {
        // 1. Get existing reservation
        var reservation = _dependencies.GetReservation(command.ReservationId);

        if (reservation == null)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.ApprovedBy,
                new[] { "Reservation not found" }
            );
        }

        if (reservation is not Reservation.PendingApprovalReservation pending)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.ApprovedBy,
                new[] { "Reservation is not pending approval" }
            );
        }

        // 2. Apply confirmation operation with approver
        var confirmOperation = new ConfirmReservationOperation(command.ApprovedBy);
        var result = confirmOperation.Transform(reservation);

        // 3. Convert to event
        if (result is Reservation.ConfirmedReservation confirmed)
        {
            return confirmed.ToApprovedEvent(command.ApprovedBy);
        }

        return result.ToEvent();
    }
}