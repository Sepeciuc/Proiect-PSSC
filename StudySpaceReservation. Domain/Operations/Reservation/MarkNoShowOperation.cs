using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class MarkNoShowOperation : DomainOperation<IReservation>
{
    private readonly DateTime _currentTime;

    public MarkNoShowOperation(DateTime currentTime)
    {
        _currentTime = currentTime;
    }

    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.ConfirmedReservation confirmed => OnConfirmed(confirmed),
            _ => entity
        };
    }

    private IReservation OnConfirmed(Entities.Reservation.Reservation.ConfirmedReservation reservation)
    {
        // Check if the check-in window has expired (15 minutes after start time)
        var checkInWindowEnd = reservation.TimeSlot.StartTime.AddMinutes(15);

        if (_currentTime <= checkInWindowEnd)
        {
            return reservation; // Still within check-in window
        }

        return new Entities.Reservation.Reservation.NoShowReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            _currentTime
        );
    }
}