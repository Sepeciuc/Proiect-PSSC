using StudySpaceReservation.Domain.Entities.Penalty;

namespace StudySpaceReservation.Domain.Events;

public static class PenaltyEventExtensions
{
    public static IPenaltyEvent ToEvent(this IPenalty penalty)
    {
        return penalty switch
        {
            Penalty.ActivePenalty active => new PenaltyEvents.PenaltyAppliedEvent(
                active.Id,
                active.UserId,
                active.Type,
                active.Reason,
                active.StartDate,
                active.EndDate
            ),

            Penalty.ExpiredPenalty expired => new PenaltyEvents.PenaltyExpiredEvent(
                expired.Id,
                expired.UserId,
                expired.ExpiredAt
            ),

            Penalty.InvalidPenalty invalid => new PenaltyEvents.PenaltyFailedEvent(
                invalid.Id,
                invalid.UserId,
                invalid.Reasons
            ),

            _ => throw new InvalidOperationException($"Cannot convert {penalty.GetType().Name} to event")
        };
    }
}