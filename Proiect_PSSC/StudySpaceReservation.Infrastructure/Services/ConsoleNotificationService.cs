using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Repositories;

namespace StudySpaceReservation.Infrastructure.Services;

public class ConsoleNotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUserRepository _userRepository;

    public ConsoleNotificationService(
        INotificationRepository notificationRepository,
        IUserRepository userRepository)
    {
        _notificationRepository = notificationRepository;
        _userRepository = userRepository;
    }

    public async Task SendAsync(UserId userId, string message, NotificationChannel channel = NotificationChannel.Email)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        PrintNotification(channel, userName, message);
        await Task.CompletedTask;
    }

    public async Task SendReservationConfirmationAsync(
        UserId userId,
        ReservationId reservationId,
        string confirmationCode,
        DateTime startTime)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            ✅ RESERVATION CONFIRMED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Confirmation Code: {confirmationCode}
            Start Time: {startTime: yyyy-MM-dd HH:mm}
            
            Please arrive within 15 minutes of your start time.
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);

        // Schedule reminders
        await _notificationRepository.ScheduleReminderAsync(
            userId,
            reservationId,
            NotificationType.Reminder24Hours,
            $"Reminder: You have a reservation tomorrow at {startTime:HH:mm}",
            startTime.AddHours(-24)
        );

        await _notificationRepository.ScheduleReminderAsync(
            userId,
            reservationId,
            NotificationType.Reminder1Hour,
            $"Reminder:  Your reservation starts in 1 hour at {startTime:HH:mm}",
            startTime.AddHours(-1)
        );
    }

    public async Task SendReservationCancellationAsync(
        UserId userId,
        ReservationId reservationId,
        string reason)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            ❌ RESERVATION CANCELLED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Reservation ID: {reservationId}
            Reason: {reason}
            
            You can make a new reservation at any time. 
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);

        // Cancel pending reminders
        await _notificationRepository.DeleteByReservationAsync(reservationId);
    }

    public async Task SendReservationApprovalAsync(
        UserId userId,
        ReservationId reservationId,
        string confirmationCode)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            ✅ RESERVATION APPROVED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Your reservation has been approved by an administrator.
            Confirmation Code: {confirmationCode}
            
            Please remember to check in on time.
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);
        await Task.CompletedTask;
    }

    public async Task SendReservationRejectionAsync(
        UserId userId,
        ReservationId reservationId,
        string reason)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            ❌ RESERVATION REJECTED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Your reservation request has been rejected.
            Reason: {reason}
            
            Please contact the administrator for more information.
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);

        // Cancel pending reminders
        await _notificationRepository.DeleteByReservationAsync(reservationId);
    }

    public async Task SendReminderAsync(
        UserId userId,
        ReservationId reservationId,
        DateTime startTime,
        int minutesBefore)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var timeDescription = minutesBefore >= 60
            ? $"{minutesBefore / 60} hour(s)"
            : $"{minutesBefore} minutes";

        var message = $"""
            ⏰ RESERVATION REMINDER
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Your reservation starts in {timeDescription}.
            Start Time: {startTime:yyyy-MM-dd HH:mm}
            
            Don't forget to check in!
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Push, userName, message);
        await Task.CompletedTask;
    }

    public async Task SendNoShowNotificationAsync(UserId userId, ReservationId reservationId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            ⚠️ NO-SHOW RECORDED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            You have been marked as a no-show for your reservation. 
            Reservation ID: {reservationId}
            
            Repeated no-shows may result in temporary suspension
            of your reservation privileges.
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);
        await Task.CompletedTask;
    }

    public async Task SendPenaltyNotificationAsync(
        UserId userId,
        PenaltyId penaltyId,
        DateTime blockedUntil,
        string reason)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            🚫 ACCESS RESTRICTED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Your reservation privileges have been temporarily suspended.
            
            Reason: {reason}
            Blocked Until: {blockedUntil:yyyy-MM-dd HH:mm}
            
            Please contact the administrator if you have questions.
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);
        await Task.CompletedTask;
    }

    public async Task SendPenaltyExpiredNotificationAsync(UserId userId, PenaltyId penaltyId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        var userName = GetUserName(user);

        var message = $"""
            ✅ ACCESS RESTORED
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            Your reservation privileges have been restored.
            
            You can now make reservations again.
            Please remember to check in on time to avoid future penalties.
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            """;

        PrintNotification(NotificationChannel.Email, userName, message);
        await Task.CompletedTask;
    }

    public async Task ProcessPendingNotificationsAsync()
    {
        var pendingNotifications = await _notificationRepository.GetPendingAsync(DateTime.UtcNow);

        foreach (var notification in pendingNotifications)
        {
            var user = await _userRepository.GetByIdAsync(UserId.Parse(notification.UserId));
            var userName = GetUserName(user);
            var channel = Enum.Parse<NotificationChannel>(notification.Channel, true);

            PrintNotification(channel, userName, notification.Message);

            await _notificationRepository.MarkAsSentAsync(notification.Id, DateTime.UtcNow);
        }

        if (pendingNotifications.Count > 0)
        {
            Console.WriteLine($"\n📬 Processed {pendingNotifications.Count} pending notification(s).\n");
        }
    }

    private static string GetUserName(Domain.Entities.User.IUser? user)
    {
        return user switch
        {
            Domain.Entities.User.User.ActiveUser a => a.Name,
            Domain.Entities.User.User.BlockedUser b => b.Name,
            Domain.Entities.User.User.ValidatedUser v => v.Name,
            _ => "Unknown User"
        };
    }

    private static void PrintNotification(NotificationChannel channel, string userName, string message)
    {
        var channelIcon = channel == NotificationChannel.Email ? "📧" : "📱";
        var channelName = channel == NotificationChannel.Email ? "EMAIL" : "PUSH";

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n{channelIcon} [{channelName}] To: {userName}");
        Console.ResetColor();
        Console.WriteLine(message);
    }
}