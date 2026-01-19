using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.Operations.Reservation;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Workflows;

public record CreateReservationDependencies(
    Func<UserId, User.ActiveUser?> GetActiveUser,
    Func<SpaceId, TimeSlot, bool> IsSpaceAvailable,
    Func<SpaceId, SpaceType> GetSpaceType,
    Func<UserId, SpaceType, DateTime, int> GetUserDailyUsage,
    IReadOnlyCollection<ReservationRule> Rules
);

public record ApproveReservationDependencies(
    Func<ReservationId, IReservation?> GetReservation
);

public record CancelReservationDependencies(
    Func<ReservationId, IReservation?> GetReservation
);

public record CheckInDependencies(
    Func<ReservationId, IReservation?> GetReservation
);

public record CheckOutDependencies(
    Func<ReservationId, IReservation?> GetReservation
);

public record ProcessNoShowsDependencies(
    Func<DateTime, IReadOnlyList<IReservation>> GetConfirmedWithoutCheckIn,
    Func<UserId, UserStatistics?> GetUserStatistics,
    Action<UserId, UserStatistics> UpdateUserStatistics,
    Action<UserId, DateTime, string> BlockUser
);