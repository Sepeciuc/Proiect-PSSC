using StudySpaceReservation.ConsoleApp.UI;
using StudySpaceReservation.Domain.Commands;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Events;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Domain.Workflows;
using StudySpaceReservation.Infrastructure.Repositories;
using StudySpaceReservation.Infrastructure.Services;

namespace StudySpaceReservation.ConsoleApp.Handlers;

public class ReservationHandler
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ISpaceRepository _spaceRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;
    private readonly UserHandler _userHandler;
    private readonly SpaceHandler _spaceHandler;

    public ReservationHandler(
        IReservationRepository reservationRepository,
        ISpaceRepository spaceRepository,
        IUserRepository userRepository,
        INotificationService notificationService,
        UserHandler userHandler,
        SpaceHandler spaceHandler)
    {
        _reservationRepository = reservationRepository;
        _spaceRepository = spaceRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _userHandler = userHandler;
        _spaceHandler = spaceHandler;
    }

    public async Task CreateReservationAsync()
    {
        ConsoleHelper.WriteSubHeader("Create New Reservation");

        if (!_userHandler.IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        if (_userHandler.CurrentUser is User.BlockedUser blocked)
        {
            ConsoleHelper.WriteError($"Your account is blocked until {blocked.BlockedUntil:yyyy-MM-dd HH:mm}.");
            ConsoleHelper.WriteInfo($"Reason: {blocked.BlockReason}");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // 1. Select space
        var selectedSpace = await _spaceHandler.SelectSpaceAsync("Select a space to reserve:");
        if (selectedSpace == null)
        {
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var spaceId = selectedSpace switch
        {
            Space.AvailableSpace a => a.Id,
            _ => throw new InvalidOperationException("Invalid space")
        };

        var spaceName = await _spaceHandler.GetSpaceNameAsync(spaceId.Value);
        var spaceType = await _spaceRepository.GetSpaceTypeAsync(spaceId);

        // Show rules
        var rules = await _reservationRepository.GetReservationRulesAsync();
        var rule = rules.FirstOrDefault(r => r.SpaceType == spaceType);
        if (rule != null)
        {
            ConsoleHelper.WriteInfo($"Rules for {spaceType} spaces:");
            ConsoleHelper.WriteInfo($"  • Maximum duration: {rule.MaxDurationMinutes} minutes ({rule.MaxDurationMinutes / 60} hours)");
            if (rule.RequiresApprovalAfterMinutes.HasValue)
            {
                ConsoleHelper.WriteInfo($"  • Reservations over {rule.RequiresApprovalAfterMinutes} minutes require approval");
            }
        }

        // 2. Select date and time
        var startTime = ConsoleHelper.PromptDateTime("Enter reservation start time:");

        var durationMinutes = ConsoleHelper.PromptInt(
            "Duration in minutes:",
            defaultValue: 60,
            min: 15,
            max: rule?.MaxDurationMinutes ?? 240
        );

        var endTime = startTime.AddMinutes(durationMinutes);

        // 3. Check availability
        var timeSlot = TimeSlot.Create(startTime, endTime);
        var isAvailable = await _reservationRepository.IsSpaceAvailableAsync(spaceId, timeSlot);
        if (!isAvailable)
        {
            ConsoleHelper.WriteError("This space is not available for the selected time slot.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // 4. Select equipment (optional)
        var equipmentIds = await _spaceHandler.SelectEquipmentAsync(spaceId);

        // 5. Confirm reservation
        ConsoleHelper.WriteSubHeader("Reservation Summary");
        ConsoleHelper.WriteInfo($"Space: {spaceName}");
        ConsoleHelper.WriteInfo($"Date: {startTime:yyyy-MM-dd}");
        ConsoleHelper.WriteInfo($"Time: {startTime:HH:mm} - {endTime:HH: mm}");
        ConsoleHelper.WriteInfo($"Duration: {durationMinutes} minutes");
        if (equipmentIds.Any())
        {
            ConsoleHelper.WriteInfo($"Equipment: {equipmentIds.Count} item(s)");
        }

        if (!ConsoleHelper.PromptConfirm("Confirm reservation? "))
        {
            ConsoleHelper.WriteWarning("Reservation cancelled.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // 6. Create reservation
        var userId = _userHandler.GetCurrentUserId();
        var command = new CreateReservationCommand(userId, spaceId, startTime, endTime, equipmentIds);

        var dependencies = new CreateReservationDependencies(
            id => GetActiveUser(id).Result,
            (sId, ts) => _reservationRepository.IsSpaceAvailableAsync(sId, ts).Result,
            sId => _spaceRepository.GetSpaceTypeAsync(sId).Result,
            (uId, st, d) => _reservationRepository.GetUserDailyUsageAsync(uId, st, d).Result,
            rules
        );

        var workflow = new CreateReservationWorkflow(dependencies);
        var result = workflow.Execute(command);

        // 7. Handle result
        await HandleReservationResultAsync(result);

        ConsoleHelper.PressAnyKeyToContinue();
    }

    private async Task HandleReservationResultAsync(IReservationEvent result)
    {
        switch (result)
        {
            case ReservationEvents.ReservationCreatedEvent created:
                await SaveConfirmedReservationAsync(created);
                ConsoleHelper.WriteEventSuccess(
                    "Reservation Confirmed",
                    $"Confirmation Code: {created.ConfirmationCode.Value}\n" +
                    $"Date: {created.TimeSlot.StartTime:yyyy-MM-dd}\n" +
                    $"Time:  {created.TimeSlot.StartTime:HH:mm} - {created.TimeSlot.EndTime:HH:mm}"
                );
                await _notificationService.SendReservationConfirmationAsync(
                    created.UserId,
                    created.ReservationId,
                    created.ConfirmationCode.Value,
                    created.TimeSlot.StartTime
                );
                break;

            case ReservationEvents.ReservationPendingApprovalEvent pending:
                await SavePendingReservationAsync(pending);
                ConsoleHelper.WriteWarning("Reservation requires approval");
                ConsoleHelper.WriteInfo("An administrator will review your request.");
                ConsoleHelper.WriteInfo($"Requested time: {pending.TimeSlot.StartTime:yyyy-MM-dd HH:mm} - {pending.TimeSlot.EndTime:HH:mm}");
                break;

            case ReservationEvents.ReservationFailedEvent failed:
                ConsoleHelper.WriteEventFailure("Reservation Failed", failed.Reasons);
                break;

            case ReservationEvents.ReservationValidationFailedEvent validationFailed:
                ConsoleHelper.WriteEventFailure("Validation Failed", validationFailed.Reasons);
                break;

            default:
                ConsoleHelper.WriteError($"Unexpected result: {result.GetType().Name}");
                break;
        }
    }

    private async Task SaveConfirmedReservationAsync(ReservationEvents.ReservationCreatedEvent evt)
    {
        var reservation = new Reservation.ConfirmedReservation(
            evt.ReservationId,
            evt.UserId,
            evt.SpaceId,
            evt.TimeSlot,
            Array.Empty<EquipmentId>(),
            evt.ConfirmationCode,
            evt.CreatedAt,
            null,
            null
        );

        await _reservationRepository.CreateAsync(reservation);
    }

    private async Task SavePendingReservationAsync(ReservationEvents.ReservationPendingApprovalEvent evt)
    {
        var reservation = new Reservation.PendingApprovalReservation(
            evt.ReservationId,
            evt.UserId,
            evt.SpaceId,
            evt.TimeSlot,
            Array.Empty<EquipmentId>(),
            evt.CreatedAt
        );

        await _reservationRepository.CreateAsync(reservation);
    }

    private async Task<User.ActiveUser?> GetActiveUser(UserId userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        return user as User.ActiveUser;
    }

    public async Task ShowMyReservationsAsync()
    {
        ConsoleHelper.WriteSubHeader("My Reservations");

        if (!_userHandler.IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var userId = _userHandler.GetCurrentUserId();
        var reservations = await _reservationRepository.GetByUserAsync(userId);

        if (!reservations.Any())
        {
            ConsoleHelper.WriteInfo("You have no reservations.");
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

    public async Task CancelReservationAsync()
    {
        ConsoleHelper.WriteSubHeader("Cancel Reservation");

        if (!_userHandler.IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var userId = _userHandler.GetCurrentUserId();
        var reservations = await _reservationRepository.GetByUserAsync(userId);

        var cancellableReservations = reservations
            .Where(r => r is Reservation.ConfirmedReservation or Reservation.PendingApprovalReservation)
            .ToList();

        if (!cancellableReservations.Any())
        {
            ConsoleHelper.WriteInfo("You have no reservations that can be cancelled.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        TablePrinter.PrintReservations(
            cancellableReservations,
            id => _spaceHandler.GetSpaceNameAsync(id).Result,
            id => _userHandler.GetUserNameAsync(id).Result
        );

        var selectedReservation = ConsoleHelper.PromptSelection(
            "Select reservation to cancel:",
            cancellableReservations,
            r => r switch
            {
                Reservation.ConfirmedReservation c => $"{c.ConfirmationCode.Value} - {c.TimeSlot.StartTime:MM-dd HH:mm}",
                Reservation.PendingApprovalReservation p => $"Pending - {p.TimeSlot.StartTime:MM-dd HH: mm}",
                _ => "Unknown"
            }
        );

        var reason = ConsoleHelper.PromptText("Reason for cancellation:", "Personal reasons");

        if (!ConsoleHelper.PromptConfirm("Are you sure you want to cancel this reservation?"))
        {
            return;
        }

        var reservationId = selectedReservation switch
        {
            Reservation.ConfirmedReservation c => c.Id,
            Reservation.PendingApprovalReservation p => p.Id,
            _ => throw new InvalidOperationException()
        };

        var command = new CancelReservationCommand(reservationId, userId, reason);
        var dependencies = new CancelReservationDependencies(
            id => _reservationRepository.GetByIdAsync(id).Result
        );

        var workflow = new CancelReservationWorkflow(dependencies);
        var result = workflow.Execute(command);

        switch (result)
        {
            case ReservationEvents.ReservationCancelledEvent cancelled:
                var cancelledReservation = new Reservation.CancelledReservation(
                    cancelled.ReservationId,
                    cancelled.UserId,
                    cancelled.SpaceId,
                    TimeSlot.Create(DateTime.UtcNow, DateTime.UtcNow.AddHours(1)),
                    cancelled.CancelledAt,
                    cancelled.Reason,
                    cancelled.IsLateCancellation
                );
                await _reservationRepository.UpdateAsync(cancelledReservation);

                ConsoleHelper.WriteSuccess("Reservation cancelled successfully.");
                if (cancelled.IsLateCancellation)
                {
                    ConsoleHelper.WriteWarning("Note: This was a late cancellation (less than 2 hours before start time).");
                }

                await _notificationService.SendReservationCancellationAsync(
                    cancelled.UserId,
                    cancelled.ReservationId,
                    cancelled.Reason
                );
                break;

            case ReservationEvents.ReservationFailedEvent failed:
                ConsoleHelper.WriteEventFailure("Cancellation Failed", failed.Reasons);
                break;
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task CheckInAsync()
    {
        ConsoleHelper.WriteSubHeader("Check In");

        if (!_userHandler.IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var userId = _userHandler.GetCurrentUserId();
        var reservations = await _reservationRepository.GetByUserAsync(userId);

        var checkInReservations = reservations
            .Where(r => r is Reservation.ConfirmedReservation c &&
                        c.TimeSlot.IsWithinCheckInWindow(DateTime.UtcNow))
            .ToList();

        if (!checkInReservations.Any())
        {
            ConsoleHelper.WriteInfo("You have no reservations available for check-in right now.");
            ConsoleHelper.WriteInfo("Check-in is available 15 minutes before and after the start time.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var selectedReservation = ConsoleHelper.PromptSelection(
            "Select reservation to check in:",
            checkInReservations,
            r => r switch
            {
                Reservation.ConfirmedReservation c => $"{c.ConfirmationCode.Value} - {c.TimeSlot.StartTime:HH:mm}",
                _ => "Unknown"
            }
        );

        var confirmed = (Reservation.ConfirmedReservation)selectedReservation;

        var command = new CheckInCommand(confirmed.Id, userId, DateTime.UtcNow);
        var dependencies = new CheckInDependencies(
            id => _reservationRepository.GetByIdAsync(id).Result
        );

        var workflow = new CheckInWorkflow(dependencies);
        var result = workflow.Execute(command);

        switch (result)
        {
            case ReservationEvents.ReservationCheckedInEvent checkedIn:
                var checkedInReservation = new Reservation.CheckedInReservation(
                    checkedIn.ReservationId,
                    checkedIn.UserId,
                    checkedIn.SpaceId,
                    confirmed.TimeSlot,
                    confirmed.EquipmentIds,
                    confirmed.ConfirmationCode,
                    checkedIn.CheckedInAt
                );
                await _reservationRepository.UpdateAsync(checkedInReservation);

                var spaceName = await _spaceHandler.GetSpaceNameAsync(checkedIn.SpaceId.Value);
                ConsoleHelper.WriteEventSuccess(
                    "Check-In Successful",
                    $"Welcome!  You're checked in at {spaceName}\n" +
                    $"Check-in time: {checkedIn.CheckedInAt:HH:mm}\n" +
                    $"Reservation ends at: {confirmed.TimeSlot.EndTime:HH:mm}"
                );
                break;

            case ReservationEvents.CheckInFailedEvent failed:
                ConsoleHelper.WriteEventFailure("Check-In Failed", failed.Reasons);
                break;
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task CheckOutAsync()
    {
        ConsoleHelper.WriteSubHeader("Check Out");

        if (!_userHandler.IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var userId = _userHandler.GetCurrentUserId();
        var reservations = await _reservationRepository.GetByUserAsync(userId);

        var checkedInReservations = reservations
            .Where(r => r is Reservation.CheckedInReservation)
            .ToList();

        if (!checkedInReservations.Any())
        {
            ConsoleHelper.WriteInfo("You have no active sessions to check out from.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var selectedReservation = ConsoleHelper.PromptSelection(
            "Select reservation to check out:",
            checkedInReservations,
            r => r switch
            {
                Reservation.CheckedInReservation ci => $"{ci.ConfirmationCode.Value} - Checked in at {ci.CheckedInAt:HH:mm}",
                _ => "Unknown"
            }
        );

        var checkedIn = (Reservation.CheckedInReservation)selectedReservation;

        var command = new CheckOutCommand(checkedIn.Id, userId, DateTime.UtcNow);
        var dependencies = new CheckOutDependencies(
            id => _reservationRepository.GetByIdAsync(id).Result
        );

        var workflow = new CheckOutWorkflow(dependencies);
        var result = workflow.Execute(command);

        switch (result)
        {
            case ReservationEvents.ReservationCheckedOutEvent checkedOut:
                var completedReservation = new Reservation.CompletedReservation(
                    checkedOut.ReservationId,
                    checkedOut.UserId,
                    checkedOut.SpaceId,
                    checkedIn.TimeSlot,
                    checkedIn.ConfirmationCode,
                    checkedIn.CheckedInAt,
                    checkedOut.CheckedOutAt,
                    checkedOut.ActualDuration
                );
                await _reservationRepository.UpdateAsync(completedReservation);

                // Update user statistics
                var stats = await _userRepository.GetStatisticsAsync(userId) ?? UserStatistics.Empty;
                await _userRepository.UpdateStatisticsAsync(userId, stats.WithCompletedReservation());

                ConsoleHelper.WriteEventSuccess(
                    "Check-Out Successful",
                    $"Thank you for using our study spaces!\n" +
                    $"Session duration: {checkedOut.ActualDuration.Minutes} minutes\n" +
                    $"Check-out time: {checkedOut.CheckedOutAt:HH:mm}"
                );
                break;

            case ReservationEvents.CheckOutFailedEvent failed:
                ConsoleHelper.WriteEventFailure("Check-Out Failed", failed.Reasons);
                break;
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }
}