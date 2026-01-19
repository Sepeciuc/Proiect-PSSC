using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Operations.Base;

namespace StudySpaceReservation.Domain.Operations.Reservation;

public class CheckUserEligibilityOperation : DomainOperation<IReservation>
{
    private readonly Func<Entities.User.User.ActiveUser?> _getUser;

    public CheckUserEligibilityOperation(Func<Entities.User.User.ActiveUser?> getUser)
    {
        _getUser = getUser;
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
        var user = _getUser();

        if (user == null)
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                new[] { "User not found or not active" }
            );
        }

        if (user.Statistics.ShouldBeBlocked)
        {
            return new Entities.Reservation.Reservation.InvalidReservation(
                reservation.Id,
                reservation.UserId,
                new[] { $"User is blocked due to {user.Statistics.NoShowCount} no-shows" }
            );
        }

        return reservation;
    }
}