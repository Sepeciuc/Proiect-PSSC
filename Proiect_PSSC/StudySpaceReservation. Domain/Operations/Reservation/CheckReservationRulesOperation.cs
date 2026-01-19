using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.Operations.Base;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public record ReservationRule(SpaceType SpaceType, int MaxDurationMinutes, int? RequiresApprovalAfterMinutes);

public class CheckReservationRulesOperation : DomainOperation<IReservation>
{
    private readonly Func<SpaceId, SpaceType> _getSpaceType;
    private readonly Func<UserId, SpaceType, DateTime, int> _getUserDailyUsage;
    private readonly IReadOnlyCollection<ReservationRule> _rules;

    public CheckReservationRulesOperation(
        Func<SpaceId, SpaceType> getSpaceType,
        Func<UserId, SpaceType, DateTime, int> getUserDailyUsage,
        IReadOnlyCollection<ReservationRule> rules)
    {
        _getSpaceType = getSpaceType;
        _getUserDailyUsage = getUserDailyUsage;
        _rules = rules;
    }

    public override IReservation Transform(IReservation entity)
    {
        return entity switch
        {
            Entities.Reservation.Reservation.ValidatedReservation validated => OnValidated(validated),
            _ => entity
        };
    }

    private IReservation OnValidated(Entities.Reservation.Reservation.ValidatedReservation reservation)
    {
        var errors = new List<string>();
        var spaceType = _getSpaceType(reservation.SpaceId);
        var rule = _rules.FirstOrDefault(r => r.SpaceType == spaceType);

        if (rule == null)
        {
            return reservation;
        }

        // Check max duration
        if (reservation.TimeSlot.Duration.Minutes > rule.MaxDurationMinutes)
        {
            errors.Add($"Duration exceeds maximum allowed ({rule.MaxDurationMinutes} minutes) for {spaceType} spaces");
        }

        // Check daily usage
        var currentUsage = _getUserDailyUsage(
            reservation.UserId,
            spaceType,
            reservation.TimeSlot.StartTime.Date);

        var totalUsage = currentUsage + reservation.TimeSlot.Duration.Minutes;

        if (totalUsage > rule.MaxDurationMinutes)
        {
            errors.Add($"Daily limit exceeded.  Current usage: {currentUsage} minutes.  Requested: {reservation.TimeSlot.Duration.Minutes} minutes.  Max:  {rule.MaxDurationMinutes} minutes");
        }

        if (errors.Count > 0)
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                errors
            );
        }

        // Determine if approval is required
        var requiresApproval = rule.RequiresApprovalAfterMinutes.HasValue &&
                               reservation.TimeSlot.Duration.Minutes > rule.RequiresApprovalAfterMinutes.Value;

        return reservation with { RequiresApproval = requiresApproval };
    }
}