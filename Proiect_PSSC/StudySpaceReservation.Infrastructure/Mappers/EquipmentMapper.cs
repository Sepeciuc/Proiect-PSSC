using StudySpaceReservation.Domain.Entities.Equipment;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Mappers;

public static class EquipmentMapper
{
    public static IEquipment ToDomain(EquipmentEntity entity)
    {
        var equipmentId = EquipmentId.Parse(entity.Id);
        var equipmentType = Enum.Parse<EquipmentType>(entity.Type, true);

        if (!entity.IsAvailable)
        {
            return new Equipment.ValidatedEquipment(
                equipmentId,
                entity.Name,
                equipmentType,
                false
            );
        }

        return new Equipment.AvailableEquipment(
            equipmentId,
            entity.Name,
            equipmentType
        );
    }

    public static EquipmentEntity ToEntity(IEquipment equipment)
    {
        return equipment switch
        {
            Equipment.UnvalidatedEquipment u => new EquipmentEntity
            {
                Id = u.Id.Value,
                Name = u.Name,
                Type = u.Type,
                IsAvailable = true
            },
            Equipment.ValidatedEquipment v => new EquipmentEntity
            {
                Id = v.Id.Value,
                Name = v.Name,
                Type = v.Type.ToString(),
                IsAvailable = v.IsAvailable
            },
            Equipment.AvailableEquipment a => new EquipmentEntity
            {
                Id = a.Id.Value,
                Name = a.Name,
                Type = a.Type.ToString(),
                IsAvailable = true
            },
            Equipment.ReservedEquipment r => new EquipmentEntity
            {
                Id = r.Id.Value,
                Name = r.Name,
                Type = r.Type.ToString(),
                IsAvailable = false
            },
            _ => throw new InvalidOperationException($"Cannot map {equipment.GetType().Name} to entity")
        };
    }
}