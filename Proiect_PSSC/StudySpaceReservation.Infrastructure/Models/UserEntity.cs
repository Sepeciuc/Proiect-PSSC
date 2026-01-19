using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("users")]
public class UserEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("role")]
    public string Role { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual UserStatisticsEntity? Statistics { get; set; }
    public virtual ICollection<ReservationEntity> Reservations { get; set; } = new List<ReservationEntity>();
    public virtual ICollection<PenaltyEntity> Penalties { get; set; } = new List<PenaltyEntity>();
    public virtual ICollection<NotificationEntity> Notifications { get; set; } = new List<NotificationEntity>();
    public virtual ICollection<ReservationEntity> ApprovedReservations { get; set; } = new List<ReservationEntity>();
}