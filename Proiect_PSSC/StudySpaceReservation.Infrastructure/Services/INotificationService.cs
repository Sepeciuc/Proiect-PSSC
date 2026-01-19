using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Infrastructure.Services;

public interface INotificationService
{
    Task SendAsync(UserId userId, string message, NotificationChannel channel = NotificationChannel.Email);
    Task SendReservationConfirmationAsync(UserId userId, ReservationId reservationId, string confirmationCode, DateTime startTime);
    Task SendReservationCancellationAsync(UserId userId, ReservationId reservationId, string reason);
    Task SendReservationApprovalAsync(UserId userId, ReservationId reservationId, string confirmationCode);
    Task SendReservationRejectionAsync(UserId userId, ReservationId reservationId, string reason);
    Task SendReminderAsync(UserId userId, ReservationId reservationId, DateTime startTime, int minutesBefore);
    Task SendNoShowNotificationAsync(UserId userId, ReservationId reservationId);
    Task SendPenaltyNotificationAsync(UserId userId, PenaltyId penaltyId, DateTime blockedUntil, string reason);
    Task SendPenaltyExpiredNotificationAsync(UserId userId, PenaltyId penaltyId);
    Task ProcessPendingNotificationsAsync();
}