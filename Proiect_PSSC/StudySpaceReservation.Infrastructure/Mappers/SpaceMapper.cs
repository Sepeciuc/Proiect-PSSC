using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Mappers;

public static class SpaceMapper
{
    public static ISpace ToDomain(SpaceEntity entity)
    {
        var spaceId = SpaceId.Parse(entity.Id);
        var spaceType = Enum.Parse<SpaceType>(entity.Type, true);
        var capacity = Capacity.Parse(entity.Capacity);

        var equipmentIds = entity.SpaceEquipments
            .Select(se => EquipmentId.Parse(se.EquipmentId))
            .ToList();

        if (!entity.IsAvailable)
        {
            return new Space.UnavailableSpace(
                spaceId,
                entity.Name,
                spaceType,
                capacity,
                entity.Location,
                "Space is currently unavailable"
            );
        }

        return new Space.AvailableSpace(
            spaceId,
            entity.Name,
            spaceType,
            capacity,
            entity.Location,
            equipmentIds
        );
    }

    public static SpaceEntity ToEntity(ISpace space)
    {
        return space switch
        {
            Space.UnvalidatedSpace u => new SpaceEntity
            {
                Id = u.Id.Value,
                Name = u.Name,
                Type = u.Type,
                Capacity = u.Capacity,
                Location = u.Location,
                IsAvailable = true
            },
            Space.ValidatedSpace v => new SpaceEntity
            {
                Id = v.Id.Value,
                Name = v.Name,
                Type = v.Type.ToString(),
                Capacity = v.Capacity.Value,
                Location = v.Location,
                IsAvailable = v.IsAvailable
            },
            Space.AvailableSpace a => new SpaceEntity
            {
                Id = a.Id.Value,
                Name = a.Name,
                Type = a.Type.ToString(),
                Capacity = a.Capacity.Value,
                Location = a.Location,
                IsAvailable = true
            },
            Space.UnavailableSpace u => new SpaceEntity
            {
                Id = u.Id.Value,
                Name = u.Name,
                Type = u.Type.ToString(),
                Capacity = u.Capacity.Value,
                Location = u.Location,
                IsAvailable = false
            },
            _ => throw new InvalidOperationException($"Cannot map {space.GetType().Name} to entity")
        };
    }

    public static Space.ValidatedSpace ToValidatedDomain(SpaceEntity entity)
    {
        var spaceId = SpaceId.Parse(entity.Id);
        var spaceType = Enum.Parse<SpaceType>(entity.Type, true);
        var capacity = Capacity.Parse(entity.Capacity);

        var equipmentIds = entity.SpaceEquipments
            .Select(se => EquipmentId.Parse(se.EquipmentId))
            .ToList();

        return new Space.ValidatedSpace(
            spaceId,
            entity.Name,
            spaceType,
            capacity,
            entity.Location,
            entity.IsAvailable,
            equipmentIds
        );
    }
}