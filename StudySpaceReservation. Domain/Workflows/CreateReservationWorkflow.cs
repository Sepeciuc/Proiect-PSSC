using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Reservation;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Workflows;

public class CreateReservationWorkflow : IWorkflow<CreateReservationCommand, IReservationEvent>
{
    private readonly CreateReservationDependencies _dependencies;

    public CreateReservationWorkflow(CreateReservationDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReservationEvent Execute(CreateReservationCommand command)
    {
        // 1. Create initial unvalidated entity from command
        IReservation reservation = new Reservation.UnvalidatedReservation(
            ReservationId.NewId(),
            command.UserId,
            command.SpaceId,
            command.StartTime,
            command.EndTime,
            command.EquipmentIds
        );

        // 2. Chain operations
        var validateOperation = new ValidateReservationOperation();
        reservation = validateOperation.Transform(reservation);

        if (reservation is Reservation.InvalidReservation)
        {
            return reservation.ToEvent();
        }

        var checkEligibilityOperation = new CheckUserEligibilityOperation(
            () => _dependencies.GetActiveUser(command.UserId)
        );
        reservation = checkEligibilityOperation.Transform(reservation);

        if (reservation is Reservation.InvalidReservation)
        {
            return reservation.ToEvent();
        }

        var checkAvailabilityOperation = new CheckAvailabilityOperation(
            _dependencies.IsSpaceAvailable
        );
        reservation = checkAvailabilityOperation.Transform(reservation);

        if (reservation is Reservation.InvalidReservation)
        {
            return reservation.ToEvent();
        }

        var checkRulesOperation = new CheckReservationRulesOperation(
            _dependencies.GetSpaceType,
            _dependencies.GetUserDailyUsage,
            _dependencies.Rules
        );
        reservation = checkRulesOperation.Transform(reservation);

        if (reservation is Reservation.InvalidReservation)
        {
            return reservation.ToEvent();
        }

        var confirmOperation = new ConfirmReservationOperation();
        reservation = confirmOperation.Transform(reservation);

        // 3. Convert final state to event
        return reservation.ToEvent();
    }
}