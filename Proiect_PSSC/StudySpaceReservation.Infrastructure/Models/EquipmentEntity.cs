using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("equipment")]
public class EquipmentEntity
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

    [Column("is_available")]
    public bool IsAvailable { get; set; } = true;

    // Navigation properties
    public virtual ICollection<SpaceEquipmentEntity> SpaceEquipments { get; set; } = new List<SpaceEquipmentEntity>();
    public virtual ICollection<ReservationEquipmentEntity> ReservationEquipments { get; set; } = new List<ReservationEquipmentEntity>();
}