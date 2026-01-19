using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("spaces")]
public class SpaceEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("type")]
    public string Type { get; set; } = string.Empty;

    [Column("capacity")]
    public int Capacity { get; set; }

    [MaxLength(255)]
    [Column("location")]
    public string? Location { get; set; }

    [Column("is_available")]
    public bool IsAvailable { get; set; } = true;

    // Navigation properties
    public virtual ICollection<ReservationEntity> Reservations { get; set; } = new List<ReservationEntity>();
    public virtual ICollection<SpaceEquipmentEntity> SpaceEquipments { get; set; } = new List<SpaceEquipmentEntity>();
}