using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Penalty;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Workflows;

public class ApplyPenaltyWorkflow : IWorkflow<ApplyPenaltyCommand, IPenaltyEvent>
{
    public IPenaltyEvent Execute(ApplyPenaltyCommand command)
    {
        // 1. Create initial unvalidated penalty
        IPenalty penalty = new Penalty.UnvalidatedPenalty(
            PenaltyId.NewId(),
            command.UserId,
            command.Type.ToString(),
            command.Reason,
            command.DurationDays
        );

        // 2. Validate
        var validateOperation = new ValidatePenaltyOperation();
        penalty = validateOperation.Transform(penalty);

        if (penalty is Penalty.InvalidPenalty)
        {
            return penalty.ToEvent();
        }

        // 3. Apply penalty
        var applyOperation = new ApplyPenaltyOperation();
        penalty = applyOperation.Transform(penalty);

        // 4. Convert to event
        return penalty.ToEvent();
    }
}