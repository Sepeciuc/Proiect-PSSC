using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("reservation_rules")]
public class ReservationRuleEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("space_type")]
    public string SpaceType { get; set; } = string.Empty;

    [Column("max_duration_minutes")]
    public int MaxDurationMinutes { get; set; }

    [Column("requires_approval_after_minutes")]
    public int? RequiresApprovalAfterMinutes { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}