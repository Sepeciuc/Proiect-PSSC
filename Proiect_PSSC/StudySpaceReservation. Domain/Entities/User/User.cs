using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.User;

public static class User
{
    public record UnvalidatedUser(
        UserId Id,
        string Email,
        string Name,
        string Role
    ) : IUser;

    public record ValidatedUser(
        UserId Id,
        EmailAddress Email,
        string Name,
        UserRole Role,
        DateTime CreatedAt,
        bool IsActive
    ) : IUser;

    public record ActiveUser(
        UserId Id,
        EmailAddress Email,
        string Name,
        UserRole Role,
        DateTime CreatedAt,
        UserStatistics Statistics
    ) : IUser;

    public record BlockedUser(
        UserId Id,
        EmailAddress Email,
        string Name,
        UserRole Role,
        DateTime CreatedAt,
        DateTime BlockedUntil,
        string BlockReason,
        UserStatistics Statistics
    ) : IUser;

    public record InvalidUser(
        UserId Id,
        IEnumerable<string> Reasons
    ) : IUser;
}

public record UserStatistics(
    int TotalReservations,
    int CompletedReservations,
    int CancelledReservations,
    int NoShowCount,
    DateTime? LastNoShowAt
)
{
    public static UserStatistics Empty => new(0, 0, 0, 0, null);

    public bool ShouldBeBlocked => NoShowCount >= 3;

    public UserStatistics WithNoShow(DateTime noShowTime) =>
        this with
        {
            NoShowCount = NoShowCount + 1,
            LastNoShowAt = noShowTime
        };

    public UserStatistics WithCompletedReservation() =>
        this with
        {
            TotalReservations = TotalReservations + 1,
            CompletedReservations = CompletedReservations + 1
        };

    public UserStatistics WithCancelledReservation() =>
        this with
        {
            CancelledReservations = CancelledReservations + 1
        };

    public UserStatistics Reset() =>
        this with { NoShowCount = 0, LastNoShowAt = null };
}