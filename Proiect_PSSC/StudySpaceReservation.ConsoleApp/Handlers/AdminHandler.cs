using StudySpaceReservation.ConsoleApp.UI;
using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Domain.Workflows;
using StudySpaceReservation.Infrastructure.Repositories;
using StudySpaceReservation.Infrastructure.Services;

namespace StudySpaceReservation.ConsoleApp.Handlers;

public class AdminHandler
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly INotificationService _notificationService;
    private readonly UserHandler _userHandler;
    private readonly SpaceHandler _spaceHandler;

    public AdminHandler(
        IReservationRepository reservationRepository,
        IUserRepository userRepository,
        IPenaltyRepository penaltyRepository,
        INotificationService notificationService,
        UserHandler userHandler,
        SpaceHandler spaceHandler)
    {
        _reservationRepository = reservationRepository;
        _userRepository = userRepository;
        _penaltyRepository = penaltyRepository;
        _notificationService = notificationService;
        _userHandler = userHandler;
        _spaceHandler = spaceHandler;
    }

    public async Task ShowAllReservationsAsync()
    {
        ConsoleHelper.WriteSubHeader("All Reservations");

        var statusOptions = new[] { "All", "Pending", "Confirmed", "CheckedIn", "Completed", "Cancelled", "NoShow" };
        var selectedStatus = ConsoleHelper.PromptSelection("Filter by status:", statusOptions, s => s);

        IReadOnlyList<IReservation> reservations;

        if (selectedStatus == "All")
        {
            var allReservations = new List<IReservation>();
            foreach (var status in Enum.GetValues<ReservationStatus>())
            {
                var statusReservations = await _reservationRepository.GetByStatusAsync(status);
                allReservations.AddRange(statusReservations);
            }
            reservations = allReservations.OrderByDescending(r => GetReservationStartTime(r)).ToList();
        }
        else
        {
            var status = Enum.Parse<ReservationStatus>(selectedStatus);
            reservations = await _reservationRepository.GetByStatusAsync(status);
        }

        if (!reservations.Any())
        {
            ConsoleHelper.WriteInfo("No reservations found.");
        }
        else
        {
            TablePrinter.PrintReservations(
                reservations,
                id => _spaceHandler.GetSpaceNameAsync(id).Result,
                id => _userHandler.GetUserNameAsync(id).Result
            );
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    private static DateTime GetReservationStartTime(IReservation reservation)
    {
        return reservation switch
        {
            Reservation.ConfirmedReservation c => c.TimeSlot.StartTime,
            Reservation.PendingApprovalReservation p => p.TimeSlot.StartTime,
            Reservation.CheckedInReservation ci => ci.TimeSlot.StartTime,
            Reservation.CompletedReservation co => co.TimeSlot.StartTime,
            Reservation.CancelledReservation ca => ca.TimeSlot.StartTime,
            Reservation.NoShowReservation ns => ns.TimeSlot.StartTime,
            Reservation.ValidatedReservation v => v.TimeSlot.StartTime,
            _ => DateTime.MinValue
        };
    }

    public async Task ShowPendingApprovalsAsync()
    {
        ConsoleHelper.WriteSubHeader("Pending Approvals");

        var pendingReservations = await _reservationRepository.GetPendingApprovalsAsync();

        if (!pendingReservations.Any())
        {
            ConsoleHelper.WriteInfo("No pending approvals.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        TablePrinter.PrintPendingApprovals(
            pendingReservations,
            id => _spaceHandler.GetSpaceNameAsync(id).Result,
            id => _userHandler.GetUserNameAsync(id).Result
        );

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ApproveReservationAsync()
    {
        ConsoleHelper.WriteSubHeader("Approve Reservation");

        if (!_userHandler.IsAdmin)
        {
            ConsoleHelper.WriteError("You don't have permission to approve reservations.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var pendingReservations = await _reservationRepository.GetPendingApprovalsAsync();

        if (!pendingReservations.Any())
        {
            ConsoleHelper.WriteInfo("No pending approvals.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        TablePrinter.PrintPendingApprovals(
            pendingReservations,
            id => _spaceHandler.GetSpaceNameAsync(id).Result,
            id => _userHandler.GetUserNameAsync(id).Result
        );

        var selectedReservation = ConsoleHelper.PromptSelection(
            "Select reservation to approve:",
            pendingReservations,
            r => r switch
            {
                Reservation.PendingApprovalReservation p =>
                    $"{_userHandler.GetUserNameAsync(p.UserId.Value).Result} - {p.TimeSlot.StartTime:MM-dd HH:mm} ({p.TimeSlot.Duration.Minutes} min)",
                _ => "Unknown"
            }
        );

        if (selectedReservation is not Reservation.PendingApprovalReservation pending)
        {
            ConsoleHelper.WriteError("Invalid reservation selected.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // Show details
        var spaceName = await _spaceHandler.GetSpaceNameAsync(pending.SpaceId.Value);
        var userName = await _userHandler.GetUserNameAsync(pending.UserId.Value);

        ConsoleHelper.WriteInfo($"User: {userName}");
        ConsoleHelper.WriteInfo($"Space: {spaceName}");
        ConsoleHelper.WriteInfo($"Time: {pending.TimeSlot.StartTime:yyyy-MM-dd HH:mm} - {pending.TimeSlot.EndTime:HH:mm}");
        ConsoleHelper.WriteInfo($"Duration: {pending.TimeSlot.Duration.Minutes} minutes");

        var action = ConsoleHelper.PromptSelection(
            "Action:",
            new[] { "Approve", "Reject", "Cancel" },
            a => a
        );

        switch (action)
        {
            case "Approve":
                await ProcessApprovalAsync(pending);
                break;
            case "Reject":
                await ProcessRejectionAsync(pending);
                break;
            default:
                ConsoleHelper.WriteInfo("Action cancelled.");
                break;
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    private async Task ProcessApprovalAsync(Reservation.PendingApprovalReservation pending)
    {
        var adminId = _userHandler.GetCurrentUserId();
        var command = new ApproveReservationCommand(pending.Id, adminId);

        var dependencies = new ApproveReservationDependencies(
            id => _reservationRepository.GetByIdAsync(id).Result
        );

        var workflow = new ApproveReservationWorkflow(dependencies);
        var result = workflow.Execute(command);

        switch (result)
        {
            case ReservationEvents.ReservationApprovedEvent approved:
                var confirmedReservation = new Reservation.ConfirmedReservation(
                    approved.ReservationId,
                    approved.UserId,
                    approved.SpaceId,
                    pending.TimeSlot,
                    pending.EquipmentIds,
                    approved.ConfirmationCode,
                    pending.CreatedAt,
                    approved.ApprovedBy,
                    approved.ApprovedAt
                );
                await _reservationRepository.UpdateAsync(confirmedReservation);

                ConsoleHelper.WriteEventSuccess(
                    "Reservation Approved",
                    $"Confirmation Code: {approved.ConfirmationCode.Value}"
                );

                await _notificationService.SendReservationApprovalAsync(
                    approved.UserId,
                    approved.ReservationId,
                    approved.ConfirmationCode.Value
                );
                break;

            case ReservationEvents.ReservationFailedEvent failed:
                ConsoleHelper.WriteEventFailure("Approval Failed", failed.Reasons);
                break;
        }
    }

    private async Task ProcessRejectionAsync(Reservation.PendingApprovalReservation pending)
    {
        var reason = ConsoleHelper.PromptText("Rejection reason:");
        var adminId = _userHandler.GetCurrentUserId();

        var command = new RejectReservationCommand(pending.Id, adminId, reason);

        var dependencies = new ApproveReservationDependencies(
            id => _reservationRepository.GetByIdAsync(id).Result
        );

        var workflow = new RejectReservationWorkflow(dependencies);
        var result = workflow.Execute(command);

        switch (result)
        {
            case ReservationEvents.ReservationRejectedEvent rejected:
                var cancelledReservation = new Reservation.CancelledReservation(
                    rejected.ReservationId,
                    rejected.UserId,
                    pending.SpaceId,
                    pending.TimeSlot,
                    rejected.RejectedAt,
                    rejected.Reason,
                    false
                );
                await _reservationRepository.UpdateAsync(cancelledReservation);

                ConsoleHelper.WriteSuccess("Reservation rejected.");

                await _notificationService.SendReservationRejectionAsync(
                    rejected.UserId,
                    rejected.ReservationId,
                    rejected.Reason
                );
                break;

            case ReservationEvents.ReservationFailedEvent failed:
                ConsoleHelper.WriteEventFailure("Rejection Failed", failed.Reasons);
                break;
        }
    }

    public async Task ProcessNoShowsAsync()
    {
        ConsoleHelper.WriteSubHeader("Process No-Shows");

        if (!_userHandler.IsAdmin)
        {
            ConsoleHelper.WriteError("You don't have permission to process no-shows.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var currentTime = DateTime.UtcNow;
        ConsoleHelper.WriteInfo($"Current time: {currentTime:yyyy-MM-dd HH:mm} UTC");
        ConsoleHelper.WriteInfo("Checking for confirmed reservations without check-in...");

        var confirmedReservations = await _reservationRepository.GetConfirmedWithoutCheckInAsync(currentTime);

        if (!confirmedReservations.Any())
        {
            ConsoleHelper.WriteInfo("No no-shows detected.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        ConsoleHelper.WriteWarning($"Found {confirmedReservations.Count} potential no-show(s):");

        foreach (var reservation in confirmedReservations)
        {
            if (reservation is not Reservation.ConfirmedReservation confirmed)
                continue;

            var userName = await _userHandler.GetUserNameAsync(confirmed.UserId.Value);
            var spaceName = await _spaceHandler.GetSpaceNameAsync(confirmed.SpaceId.Value);

            ConsoleHelper.WriteInfo($"  • {userName} - {spaceName} at {confirmed.TimeSlot.StartTime:HH:mm}");
        }

        if (!ConsoleHelper.PromptConfirm("Process these as no-shows?"))
        {
            ConsoleHelper.WriteInfo("Operation cancelled.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var command = new ProcessNoShowsCommand(currentTime);

        var dependencies = new ProcessNoShowsDependencies(
            time => _reservationRepository.GetConfirmedWithoutCheckInAsync(time).Result,
            userId => _userRepository.GetStatisticsAsync(userId).Result,
            (userId, stats) => _userRepository.UpdateStatisticsAsync(userId, stats).Wait(),
            (userId, blockedUntil, reason) => _userRepository.BlockUserAsync(userId, blockedUntil, reason).Wait()
        );

        var workflow = new DetectNoShowWorkflow(dependencies);
        var events = workflow.Execute(command);

        int noShowCount = 0;
        int blockCount = 0;

        foreach (var evt in events)
        {
            switch (evt)
            {
                case ReservationEvents.ReservationNoShowEvent noShow:
                    noShowCount++;

                    // Update reservation status
                    if (confirmedReservations.FirstOrDefault(r =>
                        r is Reservation.ConfirmedReservation c && c.Id == noShow.ReservationId)
                        is Reservation.ConfirmedReservation conf)
                    {
                        var noShowReservation = new Reservation.NoShowReservation(
                            noShow.ReservationId,
                            noShow.UserId,
                            noShow.SpaceId,
                            conf.TimeSlot,
                            noShow.MarkedAt
                        );
                        await _reservationRepository.UpdateAsync(noShowReservation);
                    }

                    await _notificationService.SendNoShowNotificationAsync(noShow.UserId, noShow.ReservationId);
                    break;

                case PenaltyEvents.UserBlockedEvent blocked:
                    blockCount++;

                    // Create penalty record
                    var penalty = new Penalty.ActivePenalty(
                        PenaltyId.NewId(),
                        blocked.UserId,
                        PenaltyType.Block,
                        blocked.Reason,
                        currentTime,
                        blocked.BlockedUntil,
                        currentTime
                    );
                    await _penaltyRepository.CreateAsync(penalty);

                    await _notificationService.SendPenaltyNotificationAsync(
                        blocked.UserId,
                        penalty.Id,
                        blocked.BlockedUntil,
                        blocked.Reason
                    );
                    break;
            }
        }

        ConsoleHelper.WriteSuccess($"Processed {noShowCount} no-show(s).");
        if (blockCount > 0)
        {
            ConsoleHelper.WriteWarning($"{blockCount} user(s) have been blocked due to repeated no-shows.");
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ExpirePenaltiesAsync()
    {
        ConsoleHelper.WriteSubHeader("Expire Penalties");

        if (!_userHandler.IsAdmin)
        {
            ConsoleHelper.WriteError("You don't have permission to manage penalties.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var currentTime = DateTime.UtcNow;
        var expiredPenalties = await _penaltyRepository.GetExpiredPenaltiesAsync(currentTime);

        if (!expiredPenalties.Any())
        {
            ConsoleHelper.WriteInfo("No penalties to expire.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        ConsoleHelper.WriteInfo($"Found {expiredPenalties.Count} expired penalty(ies).");

        var command = new ExpirePenaltiesCommand(currentTime);

        var dependencies = new ExpirePenaltiesDependencies(
            time => _penaltyRepository.GetExpiredPenaltiesAsync(time).Result,
            userId => _userRepository.UnblockUserAsync(userId).Wait()
        );

        var workflow = new ExpirePenaltiesWorkflow(dependencies);
        var events = workflow.Execute(command);

        int expiredCount = 0;

        foreach (var evt in events)
        {
            switch (evt)
            {
                case PenaltyEvents.PenaltyExpiredEvent expired:
                    expiredCount++;
                    await _penaltyRepository.DeactivateAsync(expired.PenaltyId);
                    break;

                case PenaltyEvents.UserUnblockedEvent unblocked:
                    await _notificationService.SendPenaltyExpiredNotificationAsync(
                        unblocked.UserId,
                        PenaltyId.NewId() // placeholder
                    );
                    break;
            }
        }

        ConsoleHelper.WriteSuccess($"Expired {expiredCount} penalty(ies).");
        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ShowUserPenaltiesAsync()
    {
        ConsoleHelper.WriteSubHeader("User Penalties");

        var users = await _userRepository.GetAllAsync();
        var selectedUser = ConsoleHelper.PromptSelection(
            "Select user to view penalties:",
            users,
            user => user switch
            {
                User.ActiveUser a => $"{a.Name} ({a.Email.Value})",
                User.BlockedUser b => $"{b.Name} ({b.Email.Value}) [BLOCKED]",
                _ => "Unknown"
            }
        );

        var userId = selectedUser switch
        {
            User.ActiveUser a => a.Id,
            User.BlockedUser b => b.Id,
            _ => throw new InvalidOperationException()
        };

        var penalties = await _penaltyRepository.GetByUserAsync(userId);

        if (!penalties.Any())
        {
            ConsoleHelper.WriteInfo("This user has no penalty history.");
        }
        else
        {
            ConsoleHelper.WriteInfo($"Penalty history ({penalties.Count} record(s)):");

            foreach (var penalty in penalties)
            {
                switch (penalty)
                {
                    case Penalty.ActivePenalty active:
                        ConsoleHelper.WriteWarning(
                            $"  [ACTIVE] {active.Type}:  {active.Reason} " +
                            $"(until {active.EndDate:yyyy-MM-dd})");
                        break;
                    case Penalty.ExpiredPenalty expired:
                        ConsoleHelper.WriteInfo(
                            $"  [EXPIRED] {expired.Type}:  {expired.Reason} " +
                            $"({expired.StartDate:yyyy-MM-dd} - {expired.EndDate:yyyy-MM-dd})");
                        break;
                }
            }
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ManualBlockUserAsync()
    {
        ConsoleHelper.WriteSubHeader("Block User");

        if (!_userHandler.IsAdmin)
        {
            ConsoleHelper.WriteError("You don't have permission to block users.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var users = await _userRepository.GetAllAsync();
        var activeUsers = users.Where(u => u is User.ActiveUser).ToList();

        if (!activeUsers.Any())
        {
            ConsoleHelper.WriteInfo("No active users to block.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var selectedUser = ConsoleHelper.PromptSelection(
            "Select user to block:",
            activeUsers,
            user => user switch
            {
                User.ActiveUser a => $"{a.Name} ({a.Email.Value}) - {a.Role}",
                _ => "Unknown"
            }
        );

        if (selectedUser is not User.ActiveUser active)
        {
            ConsoleHelper.WriteError("Invalid user selected.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var reason = ConsoleHelper.PromptText("Block reason:");
        var durationDays = ConsoleHelper.PromptInt("Block duration (days):", 7, 1, 365);

        if (!ConsoleHelper.PromptConfirm($"Block {active.Name} for {durationDays} days? "))
        {
            ConsoleHelper.WriteInfo("Operation cancelled.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var blockedUntil = DateTime.UtcNow.AddDays(durationDays);
        await _userRepository.BlockUserAsync(active.Id, blockedUntil, reason);

        // Create penalty record
        var penalty = new Penalty.ActivePenalty(
            PenaltyId.NewId(),
            active.Id,
            PenaltyType.Block,
            reason,
            DateTime.UtcNow,
            blockedUntil,
            DateTime.UtcNow
        );
        await _penaltyRepository.CreateAsync(penalty);

        await _notificationService.SendPenaltyNotificationAsync(
            active.Id,
            penalty.Id,
            blockedUntil,
            reason
        );

        ConsoleHelper.WriteSuccess($"User {active.Name} has been blocked until {blockedUntil:yyyy-MM-dd}.");
        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ManualUnblockUserAsync()
    {
        ConsoleHelper.WriteSubHeader("Unblock User");

        if (!_userHandler.IsAdmin)
        {
            ConsoleHelper.WriteError("You don't have permission to unblock users.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var users = await _userRepository.GetAllAsync();
        var blockedUsers = users.Where(u => u is User.BlockedUser).ToList();

        if (!blockedUsers.Any())
        {
            ConsoleHelper.WriteInfo("No blocked users.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var selectedUser = ConsoleHelper.PromptSelection(
            "Select user to unblock:",
            blockedUsers,
            user => user switch
            {
                User.BlockedUser b => $"{b.Name} - Blocked until {b.BlockedUntil:yyyy-MM-dd} ({b.BlockReason})",
                _ => "Unknown"
            }
        );

        if (selectedUser is not User.BlockedUser blocked)
        {
            ConsoleHelper.WriteError("Invalid user selected.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        if (!ConsoleHelper.PromptConfirm($"Unblock {blocked.Name}?"))
        {
            ConsoleHelper.WriteInfo("Operation cancelled.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        await _userRepository.UnblockUserAsync(blocked.Id);

        // Deactivate active penalties
        var activePenalties = await _penaltyRepository.GetActiveByUserAsync(blocked.Id);
        foreach (var penalty in activePenalties)
        {
            var penaltyId = penalty switch
            {
                Penalty.ActivePenalty a => a.Id,
                _ => throw new InvalidOperationException()
            };
            await _penaltyRepository.DeactivateAsync(penaltyId);
        }

        await _notificationService.SendPenaltyExpiredNotificationAsync(blocked.Id, PenaltyId.NewId());

        ConsoleHelper.WriteSuccess($"User {blocked.Name} has been unblocked.");
        ConsoleHelper.PressAnyKeyToContinue();
    }
}