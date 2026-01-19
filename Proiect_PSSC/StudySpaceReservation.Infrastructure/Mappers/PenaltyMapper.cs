using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Mappers;

public static class PenaltyMapper
{
    public static IPenalty ToDomain(PenaltyEntity entity)
    {
        var penaltyId = PenaltyId.Parse(entity.Id);
        var userId = UserId.Parse(entity.UserId);
        var penaltyType = Enum.Parse<PenaltyType>(entity.Type, true);

        if (!entity.IsActive || entity.EndDate <= DateTime.UtcNow)
        {
            return new Penalty.ExpiredPenalty(
                penaltyId,
                userId,
                penaltyType,
                entity.Reason,
                entity.StartDate,
                entity.EndDate,
                entity.EndDate
            );
        }

        return new Penalty.ActivePenalty(
            penaltyId,
            userId,
            penaltyType,
            entity.Reason,
            entity.StartDate,
            entity.EndDate,
            entity.CreatedAt
        );
    }

    public static PenaltyEntity ToEntity(IPenalty penalty)
    {
        return penalty switch
        {
            Penalty.UnvalidatedPenalty u => new PenaltyEntity
            {
                Id = u.Id.Value,
                UserId = u.UserId.Value,
                Type = u.Type,
                Reason = u.Reason,
                DurationDays = u.DurationDays,
                IsActive = false
            },

            Penalty.ValidatedPenalty v => new PenaltyEntity
            {
                Id = v.Id.Value,
                UserId = v.UserId.Value,
                Type = v.Type.ToString(),
                Reason = v.Reason,
                DurationDays = v.DurationDays,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(v.DurationDays),
                IsActive = false,
                CreatedAt = v.CreatedAt
            },

            Penalty.ActivePenalty a => new PenaltyEntity
            {
                Id = a.Id.Value,
                UserId = a.UserId.Value,
                Type = a.Type.ToString(),
                Reason = a.Reason,
                DurationDays = (int)(a.EndDate - a.StartDate).TotalDays,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                IsActive = true,
                CreatedAt = a.CreatedAt
            },

            Penalty.ExpiredPenalty e => new PenaltyEntity
            {
                Id = e.Id.Value,
                UserId = e.UserId.Value,
                Type = e.Type.ToString(),
                Reason = e.Reason,
                DurationDays = (int)(e.EndDate - e.StartDate).TotalDays,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsActive = false,
                CreatedAt = e.StartDate
            },

            _ => throw new InvalidOperationException($"Cannot map {penalty.GetType().Name} to entity")
        };
    }
}