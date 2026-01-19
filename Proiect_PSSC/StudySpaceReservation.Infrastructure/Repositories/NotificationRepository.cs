using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly StudySpaceDbContext _context;

    public NotificationRepository(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task<NotificationEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Notifications.FindAsync(id);
    }

    public async Task<IReadOnlyList<NotificationEntity>> GetByUserAsync(UserId userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId.Value)
            .OrderByDescending(n => n.ScheduledAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<NotificationEntity>> GetPendingAsync(DateTime upTo)
    {
        return await _context.Notifications
            .Where(n => !n.IsSent && n.ScheduledAt <= upTo)
            .OrderBy(n => n.ScheduledAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<NotificationEntity>> GetByReservationAsync(ReservationId reservationId)
    {
        return await _context.Notifications
            .Where(n => n.ReservationId == reservationId.Value)
            .ToListAsync();
    }

    public async Task<NotificationEntity> CreateAsync(NotificationEntity notification)
    {
        notification.Id = Guid.NewGuid();
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task MarkAsSentAsync(Guid id, DateTime sentAt)
    {
        var entity = await _context.Notifications.FindAsync(id);
        if (entity != null)
        {
            entity.IsSent = true;
            entity.SentAt = sentAt;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteByReservationAsync(ReservationId reservationId)
    {
        var notifications = await _context.Notifications
            .Where(n => n.ReservationId == reservationId.Value && !n.IsSent)
            .ToListAsync();

        _context.Notifications.RemoveRange(notifications);
        await _context.SaveChangesAsync();
    }

    public async Task ScheduleReminderAsync(
        UserId userId,
        ReservationId reservationId,
        NotificationType type,
        string message,
        DateTime scheduledAt,
        NotificationChannel channel = NotificationChannel.Email)
    {
        var notification = new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId.Value,
            ReservationId = reservationId.Value,
            Type = type.ToString(),
            Message = message,
            ScheduledAt = scheduledAt,
            IsSent = false,
            Channel = channel.ToString()
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }
}