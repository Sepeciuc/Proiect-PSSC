using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("space_equipment")]
[PrimaryKey(nameof(SpaceId), nameof(EquipmentId))]
public class SpaceEquipmentEntity
{
    [Column("space_id")]
    public Guid SpaceId { get; set; }

    [Column("equipment_id")]
    public Guid EquipmentId { get; set; }

    // Navigation properties
    [ForeignKey(nameof(SpaceId))]
    public virtual SpaceEntity Space { get; set; } = null!;

    [ForeignKey(nameof(EquipmentId))]
    public virtual EquipmentEntity Equipment { get; set; } = null!;
}