using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Penalty;

public class ValidatePenaltyOperation : DomainOperation<IPenalty>
{
    public override IPenalty Transform(IPenalty entity)
    {
        return entity switch
        {
            Entities.Penalty.Penalty.UnvalidatedPenalty unvalidated => OnUnvalidated(unvalidated),
            _ => entity
        };
    }

    private static IPenalty OnUnvalidated(Entities.Penalty.Penalty.UnvalidatedPenalty penalty)
    {
        var errors = new List<string>();

        if (!Enum.TryParse<PenaltyType>(penalty.Type, true, out var penaltyType))
        {
            errors.Add($"Invalid penalty type: {penalty.Type}");
        }

        if (string.IsNullOrWhiteSpace(penalty.Reason))
        {
            errors.Add("Penalty reason is required");
        }

        if (penalty.DurationDays <= 0)
        {
            errors.Add("Penalty duration must be positive");
        }

        if (errors.Count > 0)
        {
            return new Entities.Penalty.Penalty.InvalidPenalty(
                penalty.Id,
                penalty.UserId,
                errors
            );
        }

        return new Entities.Penalty.Penalty.ValidatedPenalty(
            penalty.Id,
            penalty.UserId,
            penaltyType,
            penalty.Reason,
            penalty.DurationDays,
            DateTime.UtcNow
        );
    }
}