using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.Operations.Reservation;

namespace StudySpaceReservation.Domain.Workflows;

public class DetectNoShowWorkflow
{
    private readonly ProcessNoShowsDependencies _dependencies;
    private const int NoShowThreshold = 3;
    private const int BlockDurationDays = 7;

    public DetectNoShowWorkflow(ProcessNoShowsDependencies dependencies)
    {
        _dependencies = dependencies;
    }

    public IReadOnlyList<object> Execute(ProcessNoShowsCommand command)
    {
        var events = new List<object>();

        // 1. Get all confirmed reservations without check-in past the window
        var reservationsToCheck = _dependencies.GetConfirmedWithoutCheckIn(command.CurrentTime);

        foreach (var reservation in reservationsToCheck)
        {
            if (reservation is not Reservation.ConfirmedReservation confirmed)
                continue;

            // 2. Mark as no-show
            var markNoShowOperation = new MarkNoShowOperation(command.CurrentTime);
            var result = markNoShowOperation.Transform(reservation);

            if (result is Reservation.NoShowReservation noShow)
            {
                events.Add(noShow.ToEvent());

                // 3. Update user statistics
                var stats = _dependencies.GetUserStatistics(noShow.UserId) ?? UserStatistics.Empty;
                var updatedStats = stats.WithNoShow(command.CurrentTime);
                _dependencies.UpdateUserStatistics(noShow.UserId, updatedStats);

                // 4. Check if user should be blocked
                if (updatedStats.NoShowCount >= NoShowThreshold)
                {
                    var blockedUntil = command.CurrentTime.AddDays(BlockDurationDays);
                    _dependencies.BlockUser(
                        noShow.UserId,
                        blockedUntil,
                        $"Blocked due to {updatedStats.NoShowCount} no-shows"
                    );

                    events.Add(new PenaltyEvents.UserBlockedEvent(
                        noShow.UserId,
                        blockedUntil,
                        $"Automatic block due to {updatedStats.NoShowCount} no-shows",
                        updatedStats.NoShowCount
                    ));
                }
            }
        }

        return events;
    }
}