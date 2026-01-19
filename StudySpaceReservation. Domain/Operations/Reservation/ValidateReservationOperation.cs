using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Operations.Base;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class ValidateReservationOperation : DomainOperation<IReservation>
{
    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.UnvalidatedReservation unvalidated => OnUnvalidated(unvalidated),
            _ => entity
        };
    }

    private static IReservation OnUnvalidated(Entities.Reservation.Reservation.UnvalidatedReservation reservation)
    {
        var errors = new List<string>();

        // Validate TimeSlot
        if (!TimeSlot.TryCreate(reservation.StartTime, reservation.EndTime, out var timeSlot))
        {
            errors.Add("Invalid time slot:  end time must be after start time and within allowed limits");
        }

        if (reservation.StartTime < DateTime.UtcNow.AddMinutes(-15))
        {
            errors.Add("Cannot create reservation in the past");
        }

        if (errors.Count > 0)
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                errors
            );
        }

        var requiresApproval = timeSlot!.Duration.Minutes > 120; // > 2 hours

        return new Entities.Reservation.Reservation.ValidatedReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            timeSlot,
            reservation.EquipmentIds,
            requiresApproval,
            DateTime.UtcNow
        );
    }
}