using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Events;

public static class UserEvents
{
    public record UserStatisticsUpdatedEvent(
        UserId UserId,
        UserStatistics Statistics
    ) : IUserEvent;

    public record UserNoShowRecordedEvent(
        UserId UserId,
        ReservationId ReservationId,
        int TotalNoShows,
        DateTime RecordedAt
    ) : IUserEvent;

    public record UserEligibilityCheckPassedEvent(
        UserId UserId
    ) : IUserEvent;

    public record UserEligibilityCheckFailedEvent(
        UserId UserId,
        IEnumerable<string> Reasons
    ) : IUserEvent;
}