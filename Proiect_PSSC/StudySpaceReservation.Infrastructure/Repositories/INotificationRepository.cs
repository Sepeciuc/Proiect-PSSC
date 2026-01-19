using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Repositories;

public interface INotificationRepository
{
    Task<NotificationEntity?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<NotificationEntity>> GetByUserAsync(UserId userId);
    Task<IReadOnlyList<NotificationEntity>> GetPendingAsync(DateTime upTo);
    Task<IReadOnlyList<NotificationEntity>> GetByReservationAsync(ReservationId reservationId);
    Task<NotificationEntity> CreateAsync(NotificationEntity notification);
    Task MarkAsSentAsync(Guid id, DateTime sentAt);
    Task DeleteByReservationAsync(ReservationId reservationId);

    Task ScheduleReminderAsync(
        UserId userId,
        ReservationId reservationId,
        NotificationType type,
        string message,
        DateTime scheduledAt,
        NotificationChannel channel = NotificationChannel.Email);
}