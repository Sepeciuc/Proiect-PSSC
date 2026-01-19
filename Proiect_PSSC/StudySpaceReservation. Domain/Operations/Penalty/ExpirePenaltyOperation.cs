using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Penalty;

public class ExpirePenaltyOperation : DomainOperation<IPenalty>
{
    private readonly DateTime _currentTime;

    public ExpirePenaltyOperation(DateTime currentTime)
    {
        _currentTime = currentTime;
    }

    public override IPenalty Transform(IPenalty entity)
    {
        return entity switch
        {
            Entities.Penalty.Penalty.ActivePenalty active => OnActive(active),
            _ => entity
        };
    }

    private IPenalty OnActive(Entities.Penalty.Penalty.ActivePenalty penalty)
    {
        if (_currentTime < penalty.EndDate)
        {
            return penalty; // Not yet expired
        }

        return new Entities.Penalty.Penalty.ExpiredPenalty(
            penalty.Id,
            penalty.UserId,
            penalty.Type,
            penalty.Reason,
            penalty.StartDate,
            penalty.EndDate,
            _currentTime
        );
    }
}