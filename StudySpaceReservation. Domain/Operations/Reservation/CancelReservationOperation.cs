using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class CancelReservationOperation : DomainOperation<IReservation>
{
    private readonly DateTime _cancellationTime;
    private readonly string _reason;

    public CancelReservationOperation(DateTime cancellationTime, string reason)
    {
        _cancellationTime = cancellationTime;
        _reason = reason;
    }

    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.ValidatedReservation validated => OnValidated(validated),
            Entities.Reservation.Reservation.PendingApprovalReservation pending => OnPending(pending),
            Entities.Reservation.Reservation.ConfirmedReservation confirmed => OnConfirmed(confirmed),
            _ => entity
        };
    }

    private IReservation OnValidated(Entities.Reservation.Reservation.ValidatedReservation reservation)
    {
        var isLate = IsLateCancellation(reservation.TimeSlot.StartTime);

        return new Entities.Reservation.Reservation.CancelledReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            _cancellationTime,
            _reason,
            isLate
        );
    }

    private IReservation OnPending(Entities.Reservation.Reservation.PendingApprovalReservation reservation)
    {
        var isLate = IsLateCancellation(reservation.TimeSlot.StartTime);

        return new Entities.Reservation.Reservation.CancelledReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            _cancellationTime,
            _reason,
            isLate
        );
    }

    private IReservation OnConfirmed(Entities.Reservation.Reservation.ConfirmedReservation reservation)
    {
        var isLate = IsLateCancellation(reservation.TimeSlot.StartTime);

        return new Entities.Reservation.Reservation.CancelledReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            _cancellationTime,
            _reason,
            isLate
        );
    }

    private bool IsLateCancellation(DateTime startTime)
    {
        return (_cancellationTime - startTime).TotalHours < 2;
    }
}