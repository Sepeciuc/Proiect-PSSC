using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Events;

namespace StudySpaceReservation.Domain.Workflows;

public class RejectReservationWorkflow : IWorkflow<RejectReservationCommand, IReservationEvent>
{
    private readonly ApproveReservationDependencies _dependencies;

    public RejectReservationWorkflow(ApproveReservationDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReservationEvent Execute(RejectReservationCommand command)
    {
        // 1. Get existing reservation
        var reservation = _dependencies.GetReservation(command.ReservationId);

        if (reservation == null)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.RejectedBy,
                new[] { "Reservation not found" }
            );
        }

        if (reservation is not Reservation.PendingApprovalReservation pending)
        {
            return new ReservationEvents.ReservationFailedEvent(
                command.ReservationId,
                command.RejectedBy,
                new[] { "Reservation is not pending approval" }
            );
        }

        // 2. Return rejection event
        return pending.ToRejectedEvent(command.RejectedBy, command.Reason);
    }
}