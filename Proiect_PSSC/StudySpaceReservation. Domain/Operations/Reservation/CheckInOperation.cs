using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class CheckInOperation : DomainOperation<IReservation>
{
    private readonly DateTime _checkInTime;

    public CheckInOperation(DateTime checkInTime)
    {
        _checkInTime = checkInTime;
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
        if (!reservation.TimeSlot.IsWithinCheckInWindow(_checkInTime))
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                new[] { "Check-in is only allowed within 15 minutes before or after the start time" }
            );
        }

        return new Entities.Reservation.Reservation.CheckedInReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            reservation.EquipmentIds,
            reservation.ConfirmationCode,
            _checkInTime
        );
    }
}