using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Mappers;

public static class ReservationMapper
{
    public static IReservation ToDomain(ReservationEntity entity)
    {
        var reservationId = ReservationId.Parse(entity.Id);
        var userId = UserId.Parse(entity.UserId);
        var spaceId = SpaceId.Parse(entity.SpaceId);
        var timeSlot = TimeSlot.Create(entity.StartTime, entity.EndTime);

        var equipmentIds = entity.ReservationEquipments
            .Select(re => EquipmentId.Parse(re.EquipmentId))
            .ToList();

        var status = Enum.Parse<ReservationStatus>(entity.Status, true);

        return status switch
        {
            ReservationStatus.Pending when entity.RequiresApproval =>
                new Reservation.PendingApprovalReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    equipmentIds,
                    entity.CreatedAt
                ),

            ReservationStatus.Pending =>
                new Reservation.ValidatedReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    equipmentIds,
                    entity.RequiresApproval,
                    entity.CreatedAt
                ),

            ReservationStatus.Confirmed =>
                new Reservation.ConfirmedReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    equipmentIds,
                    ConfirmationCode.TryParse(entity.ConfirmationCode, out var code)
                        ? code!
                        : ConfirmationCode.Generate(),
                    entity.CreatedAt,
                    entity.ApprovedBy.HasValue ? UserId.Parse(entity.ApprovedBy.Value) : null,
                    entity.ApprovedAt
                ),

            ReservationStatus.CheckedIn =>
                new Reservation.CheckedInReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    equipmentIds,
                    ConfirmationCode.TryParse(entity.ConfirmationCode, out var checkInCode)
                        ? checkInCode!
                        : ConfirmationCode.Generate(),
                    entity.CheckedInAt!.Value
                ),

            ReservationStatus.Completed =>
                new Reservation.CompletedReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    ConfirmationCode.TryParse(entity.ConfirmationCode, out var completedCode)
                        ? completedCode!
                        : ConfirmationCode.Generate(),
                    entity.CheckedInAt!.Value,
                    entity.CheckedOutAt!.Value,
                    Duration.Parse((int)(entity.CheckedOutAt!.Value - entity.CheckedInAt!.Value).TotalMinutes)
                ),

            ReservationStatus.Cancelled =>
                new Reservation.CancelledReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    entity.CancelledAt!.Value,
                    entity.CancellationReason ?? "No reason provided",
                    entity.IsLateCancellation
                ),

            ReservationStatus.NoShow =>
                new Reservation.NoShowReservation(
                    reservationId,
                    userId,
                    spaceId,
                    timeSlot,
                    entity.MarkedNoShowAt!.Value
                ),

            _ => throw new InvalidOperationException($"Unknown reservation status: {status}")
        };
    }

    public static ReservationEntity ToEntity(IReservation reservation)
    {
        return reservation switch
        {
            Reservation.UnvalidatedReservation u => new ReservationEntity
            {
                Id = u.Id.Value,
                UserId = u.UserId.Value,
                SpaceId = u.SpaceId.Value,
                StartTime = u.StartTime,
                EndTime = u.EndTime,
                Status = ReservationStatus.Pending.ToString(),
                RequiresApproval = false
            },

            Reservation.ValidatedReservation v => new ReservationEntity
            {
                Id = v.Id.Value,
                UserId = v.UserId.Value,
                SpaceId = v.SpaceId.Value,
                StartTime = v.TimeSlot.StartTime,
                EndTime = v.TimeSlot.EndTime,
                Status = ReservationStatus.Pending.ToString(),
                RequiresApproval = v.RequiresApproval,
                CreatedAt = v.CreatedAt
            },

            Reservation.PendingApprovalReservation p => new ReservationEntity
            {
                Id = p.Id.Value,
                UserId = p.UserId.Value,
                SpaceId = p.SpaceId.Value,
                StartTime = p.TimeSlot.StartTime,
                EndTime = p.TimeSlot.EndTime,
                Status = ReservationStatus.Pending.ToString(),
                RequiresApproval = true,
                CreatedAt = p.CreatedAt
            },

            Reservation.ConfirmedReservation c => new ReservationEntity
            {
                Id = c.Id.Value,
                UserId = c.UserId.Value,
                SpaceId = c.SpaceId.Value,
                StartTime = c.TimeSlot.StartTime,
                EndTime = c.TimeSlot.EndTime,
                Status = ReservationStatus.Confirmed.ToString(),
                ConfirmationCode = c.ConfirmationCode.Value,
                RequiresApproval = c.ApprovedBy != null,
                ApprovedBy = c.ApprovedBy?.Value,
                ApprovedAt = c.ApprovedAt,
                CreatedAt = c.CreatedAt
            },

            Reservation.CheckedInReservation ci => new ReservationEntity
            {
                Id = ci.Id.Value,
                UserId = ci.UserId.Value,
                SpaceId = ci.SpaceId.Value,
                StartTime = ci.TimeSlot.StartTime,
                EndTime = ci.TimeSlot.EndTime,
                Status = ReservationStatus.CheckedIn.ToString(),
                ConfirmationCode = ci.ConfirmationCode.Value,
                CheckedInAt = ci.CheckedInAt
            },

            Reservation.CompletedReservation comp => new ReservationEntity
            {
                Id = comp.Id.Value,
                UserId = comp.UserId.Value,
                SpaceId = comp.SpaceId.Value,
                StartTime = comp.TimeSlot.StartTime,
                EndTime = comp.TimeSlot.EndTime,
                Status = ReservationStatus.Completed.ToString(),
                ConfirmationCode = comp.ConfirmationCode.Value,
                CheckedInAt = comp.CheckedInAt,
                CheckedOutAt = comp.CheckedOutAt
            },

            Reservation.CancelledReservation can => new ReservationEntity
            {
                Id = can.Id.Value,
                UserId = can.UserId.Value,
                SpaceId = can.SpaceId.Value,
                StartTime = can.TimeSlot.StartTime,
                EndTime = can.TimeSlot.EndTime,
                Status = ReservationStatus.Cancelled.ToString(),
                CancelledAt = can.CancelledAt,
                CancellationReason = can.CancellationReason,
                IsLateCancellation = can.IsLateCancellation
            },

            Reservation.NoShowReservation ns => new ReservationEntity
            {
                Id = ns.Id.Value,
                UserId = ns.UserId.Value,
                SpaceId = ns.SpaceId.Value,
                StartTime = ns.TimeSlot.StartTime,
                EndTime = ns.TimeSlot.EndTime,
                Status = ReservationStatus.NoShow.ToString(),
                MarkedNoShowAt = ns.MarkedAsNoShowAt
            },

            _ => throw new InvalidOperationException($"Cannot map {reservation.GetType().Name} to entity")
        };
    }

    public static void UpdateEntity(ReservationEntity entity, IReservation reservation)
    {
        switch (reservation)
        {
            case Reservation.ConfirmedReservation c:
                entity.Status = ReservationStatus.Confirmed.ToString();
                entity.ConfirmationCode = c.ConfirmationCode.Value;
                entity.ApprovedBy = c.ApprovedBy?.Value;
                entity.ApprovedAt = c.ApprovedAt;
                break;

            case Reservation.CheckedInReservation ci:
                entity.Status = ReservationStatus.CheckedIn.ToString();
                entity.CheckedInAt = ci.CheckedInAt;
                break;

            case Reservation.CompletedReservation comp:
                entity.Status = ReservationStatus.Completed.ToString();
                entity.CheckedOutAt = comp.CheckedOutAt;
                break;

            case Reservation.CancelledReservation can:
                entity.Status = ReservationStatus.Cancelled.ToString();
                entity.CancelledAt = can.CancelledAt;
                entity.CancellationReason = can.CancellationReason;
                entity.IsLateCancellation = can.IsLateCancellation;
                break;

            case Reservation.NoShowReservation ns:
                entity.Status = ReservationStatus.NoShow.ToString();
                entity.MarkedNoShowAt = ns.MarkedAsNoShowAt;
                break;

            case Reservation.PendingApprovalReservation p:
                entity.Status = ReservationStatus.Pending.ToString();
                entity.RequiresApproval = true;
                break;
        }
    }
}