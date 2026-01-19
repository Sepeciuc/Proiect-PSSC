using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Operations.Base;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class ConfirmReservationOperation : DomainOperation<IReservation>
{
    private readonly UserId? _approvedBy;

    public ConfirmReservationOperation(UserId? approvedBy = null)
    {
        _approvedBy = approvedBy;
    }

    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.ValidatedReservation validated => OnValidated(validated),
            Entities.Reservation.Reservation.PendingApprovalReservation pending => OnPendingApproval(pending),
            _ => entity
        };
    }

    private IReservation OnValidated(Entities.Reservation.Reservation.ValidatedReservation reservation)
    {
        if (reservation.RequiresApproval)
        {
            return new Entities.Reservation.Reservation.PendingApprovalReservation(
                reservation.Id,
                reservation.UserId,
                reservation.SpaceId,
                reservation.TimeSlot,
                reservation.EquipmentIds,
                reservation.CreatedAt
            );
        }

        return new Entities.Reservation.Reservation.ConfirmedReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            reservation.EquipmentIds,
            ConfirmationCode.Generate(),
            reservation.CreatedAt,
            null,
            null
        );
    }

    private IReservation OnPendingApproval(Entities.Reservation.Reservation.PendingApprovalReservation reservation)
    {
        if (_approvedBy == null)
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                new[] { "Approval requires an approver" }
            );
        }

        return new Entities.Reservation.Reservation.ConfirmedReservation(
            reservation.Id,
            reservation.UserId,
            reservation.SpaceId,
            reservation.TimeSlot,
            reservation.EquipmentIds,
            ConfirmationCode.Generate(),
            reservation.CreatedAt,
            _approvedBy,
            DateTime.UtcNow
        );
    }
}