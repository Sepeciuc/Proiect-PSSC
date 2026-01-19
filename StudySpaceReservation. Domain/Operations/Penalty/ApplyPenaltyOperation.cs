using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Penalty;

public class ApplyPenaltyOperation : DomainOperation<IPenalty>
{
    public override IPenalty Transform(IPenalty entity)
    {
        return entity switch
        {
            Entities.Penalty.Penalty.ValidatedPenalty validated => OnValidated(validated),
            _ => entity
        };
    }

    private static IPenalty OnValidated(Entities.Penalty.Penalty.ValidatedPenalty penalty)
    {
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(penalty.DurationDays);

        return new Entities.Penalty.Penalty.ActivePenalty(
            penalty.Id,
            penalty.UserId,
            penalty.Type,
            penalty.Reason,
            startDate,
            endDate,
            penalty.CreatedAt
        );
    }
}