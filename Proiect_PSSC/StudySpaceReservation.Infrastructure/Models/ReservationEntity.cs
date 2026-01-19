using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("reservations")]
public class ReservationEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("space_id")]
    public Guid SpaceId { get; set; }

    [Column("start_time")]
    public DateTime StartTime { get; set; }

    [Column("end_time")]
    public DateTime EndTime { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("status")]
    public string Status { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [MaxLength(50)]
    [Column("confirmation_code")]
    public string? ConfirmationCode { get; set; }

    [Column("requires_approval")]
    public bool RequiresApproval { get; set; }

    [Column("approved_by")]
    public Guid? ApprovedBy { get; set; }

    [Column("approved_at")]
    public DateTime? ApprovedAt { get; set; }

    [Column("checked_in_at")]
    public DateTime? CheckedInAt { get; set; }

    [Column("checked_out_at")]
    public DateTime? CheckedOutAt { get; set; }

    [MaxLength(500)]
    [Column("cancellation_reason")]
    public string? CancellationReason { get; set; }

    [Column("cancelled_at")]
    public DateTime? CancelledAt { get; set; }

    [Column("is_late_cancellation")]
    public bool IsLateCancellation { get; set; }

    [Column("marked_no_show_at")]
    public DateTime? MarkedNoShowAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(UserId))]
    public virtual UserEntity User { get; set; } = null!;

    [ForeignKey(nameof(SpaceId))]
    public virtual SpaceEntity Space { get; set; } = null!;

    [ForeignKey(nameof(ApprovedBy))]
    public virtual UserEntity? Approver { get; set; }

    public virtual ICollection<ReservationEquipmentEntity> ReservationEquipments { get; set; } = new List<ReservationEquipmentEntity>();
    public virtual ICollection<NotificationEntity> Notifications { get; set; } = new List<NotificationEntity>();
}