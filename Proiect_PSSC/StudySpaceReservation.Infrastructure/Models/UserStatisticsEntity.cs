using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("user_statistics")]
public class UserStatisticsEntity
{
    [Key]
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("total_reservations")]
    public int TotalReservations { get; set; }

    [Column("completed_reservations")]
    public int CompletedReservations { get; set; }

    [Column("cancelled_reservations")]
    public int CancelledReservations { get; set; }

    [Column("no_show_count")]
    public int NoShowCount { get; set; }

    [Column("last_no_show_at")]
    public DateTime? LastNoShowAt { get; set; }

    [Column("is_blocked")]
    public bool IsBlocked { get; set; }

    [Column("blocked_until")]
    public DateTime? BlockedUntil { get; set; }

    // Navigation property
    [ForeignKey(nameof(UserId))]
    public virtual UserEntity User { get; set; } = null!;
}