using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Penalty;

namespace StudySpaceReservation.Domain.Workflows;

public record ExpirePenaltiesCommand(DateTime CurrentTime);

public record ExpirePenaltiesDependencies(
    Func<DateTime, IReadOnlyList<IPenalty>> GetExpiredPenalties,
    Action<ValueObjects.UserId> UnblockUser
);

public class ExpirePenaltiesWorkflow
{
    private readonly ExpirePenaltiesDependencies _dependencies;

    public ExpirePenaltiesWorkflow(ExpirePenaltiesDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReadOnlyList<IPenaltyEvent> Execute(ExpirePenaltiesCommand command)
    {
        var events = new List<IPenaltyEvent>();

        // 1. Get all expired penalties
        var expiredPenalties = _dependencies.GetExpiredPenalties(command.CurrentTime);

        foreach (var penalty in expiredPenalties)
        {
            if (penalty is not Penalty.ActivePenalty active)
                continue;

            // 2. Expire the penalty
            var expireOperation = new ExpirePenaltyOperation(command.CurrentTime);
            var result = expireOperation.Transform(penalty);

            if (result is Penalty.ExpiredPenalty expired)
            {
                events.Add(expired.ToEvent());

                // 3. Unblock the user
                _dependencies.UnblockUser(expired.UserId);

                events.Add(new PenaltyEvents.UserUnblockedEvent(
                    expired.UserId,
                    command.CurrentTime
                ));
            }
        }

        return events;
    }
}