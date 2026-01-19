using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Operations.Base;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class CheckAvailabilityOperation : DomainOperation<IReservation>
{
    private readonly Func<SpaceId, TimeSlot, bool> _isSpaceAvailable;

    public CheckAvailabilityOperation(Func<SpaceId, TimeSlot, bool> isSpaceAvailable)
    {
        _isSpaceAvailable = isSpaceAvailable;
    }

    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.ValidatedReservation validated => OnValidated(validated),
            _ => entity
        };
    }

    private IReservation OnValidated(Entities.Reservation.Reservation.ValidatedReservation reservation)
    {
        if (!_isSpaceAvailable(reservation.SpaceId, reservation.TimeSlot))
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                new[] { "Space is not available for the requested time slot" }
            );
        }

        return reservation;
    }
}