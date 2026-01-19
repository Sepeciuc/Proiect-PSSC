using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("notifications")]
public class NotificationEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("reservation_id")]
    public Guid? ReservationId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("type")]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Column("message")]
    public string Message { get; set; } = string.Empty;

    [Column("scheduled_at")]
    public DateTime ScheduledAt { get; set; }

    [Column("sent_at")]
    public DateTime? SentAt { get; set; }

    [Column("is_sent")]
    public bool IsSent { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("channel")]
    public string Channel { get; set; } = string.Empty;

    // Navigation properties
    [ForeignKey(nameof(UserId))]
    public virtual UserEntity User { get; set; } = null!;

    [ForeignKey(nameof(ReservationId))]
    public virtual ReservationEntity? Reservation { get; set; }
}