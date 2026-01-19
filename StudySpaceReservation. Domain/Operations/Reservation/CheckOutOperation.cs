using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Operations.Base;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class CheckOutOperation : DomainOperation<IReservation>
{
    private readonly DateTime _checkOutTime;

    public CheckOutOperation(DateTime checkOutTime)
    {
        _checkOutTime = checkOutTime;
    }

    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.CheckedInReservation checkedIn => OnCheckedIn(checkedIn),
            _ => entity
        };
    }

    private IReservation OnCheckedIn(Entities.Reservation.Reservation.CheckedInReservation reservation)
    {
        var actualMinutes = (int)(_checkOutTime - reservation.CheckedInAt).TotalMinutes;
        var duration = Duration.Parse(Math.Max(1, actualMinutes));

        return new Entities.Reservation.Reservation.CompletedReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            reservation.ConfirmationCode,
            reservation.CheckedInAt,
            _checkOutTime,
            duration
        );
    }
}