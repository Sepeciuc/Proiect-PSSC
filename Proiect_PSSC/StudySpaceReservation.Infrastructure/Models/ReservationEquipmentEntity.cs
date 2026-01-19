using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudySpaceReservation.Infrastructure.Models;

[Table("reservation_equipment")]
[PrimaryKey(nameof(ReservationId), nameof(EquipmentId))]
public class ReservationEquipmentEntity
{
    [Column("reservation_id")]
    public Guid ReservationId { get; set; }

    [Column("equipment_id")]
    public Guid EquipmentId { get; set; }

    // Navigation properties
    [ForeignKey(nameof(ReservationId))]
    public virtual ReservationEntity Reservation { get; set; } = null!;

    [ForeignKey(nameof(EquipmentId))]
    public virtual EquipmentEntity Equipment { get; set; } = null!;
}