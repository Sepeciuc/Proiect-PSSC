using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Mappers;

namespace StudySpaceReservation.Infrastructure.Repositories;

public class SpaceRepository : ISpaceRepository
{
    private readonly StudySpaceDbContext _context;

    public SpaceRepository(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task<ISpace?> GetByIdAsync(SpaceId id)
    {
        var entity = await _context.Spaces
            .Include(s => s.SpaceEquipments)
            .FirstOrDefaultAsync(s => s.Id == id.Value);

        return entity == null ? null : SpaceMapper.ToDomain(entity);
    }

    public async Task<IReadOnlyList<ISpace>> GetAllAsync()
    {
        var entities = await _context.Spaces
            .Include(s => s.SpaceEquipments)
            .ToListAsync();

        return entities.Select(SpaceMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<ISpace>> GetAvailableAsync()
    {
        var entities = await _context.Spaces
            .Include(s => s.SpaceEquipments)
            .Where(s => s.IsAvailable)
            .ToListAsync();

        return entities.Select(SpaceMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<ISpace>> GetByTypeAsync(SpaceType type)
    {
        var typeString = type.ToString();
        var entities = await _context.Spaces
            .Include(s => s.SpaceEquipments)
            .Where(s => s.Type == typeString)
            .ToListAsync();

        return entities.Select(SpaceMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<ISpace>> GetByCapacityAsync(int minCapacity)
    {
        var entities = await _context.Spaces
            .Include(s => s.SpaceEquipments)
            .Where(s => s.Capacity >= minCapacity && s.IsAvailable)
            .ToListAsync();

        return entities.Select(SpaceMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<ISpace>> SearchAsync(
        SpaceType? type,
        int? minCapacity,
        IReadOnlyCollection<EquipmentId>? requiredEquipment)
    {
        var query = _context.Spaces
            .Include(s => s.SpaceEquipments)
            .Where(s => s.IsAvailable);

        if (type.HasValue)
        {
            var typeString = type.Value.ToString();
            query = query.Where(s => s.Type == typeString);
        }

        if (minCapacity.HasValue)
        {
            query = query.Where(s => s.Capacity >= minCapacity.Value);
        }

        var entities = await query.ToListAsync();

        if (requiredEquipment != null && requiredEquipment.Count > 0)
        {
            var requiredIds = requiredEquipment.Select(e => e.Value).ToHashSet();
            entities = entities
                .Where(s => requiredIds.All(reqId =>
                    s.SpaceEquipments.Any(se => se.EquipmentId == reqId)))
                .ToList();
        }

        return entities.Select(SpaceMapper.ToDomain).ToList();
    }

    public async Task<SpaceType> GetSpaceTypeAsync(SpaceId spaceId)
    {
        var entity = await _context.Spaces.FindAsync(spaceId.Value);
        if (entity == null)
            throw new InvalidOperationException($"Space {spaceId} not found");

        return Enum.Parse<SpaceType>(entity.Type, true);
    }

    public async Task<IReadOnlyCollection<EquipmentId>> GetSpaceEquipmentAsync(SpaceId spaceId)
    {
        var equipmentIds = await _context.SpaceEquipments
            .Where(se => se.SpaceId == spaceId.Value)
            .Select(se => se.EquipmentId)
            .ToListAsync();

        return equipmentIds.Select(id => EquipmentId.Parse(id)).ToList();
    }

    public async Task<ISpace> CreateAsync(ISpace space)
    {
        var entity = SpaceMapper.ToEntity(space);
        _context.Spaces.Add(entity);
        await _context.SaveChangesAsync();

        return SpaceMapper.ToDomain(entity);
    }

    public async Task<ISpace> UpdateAsync(ISpace space)
    {
        var entity = SpaceMapper.ToEntity(space);
        _context.Spaces.Update(entity);
        await _context.SaveChangesAsync();

        return space;
    }

    public async Task SetAvailabilityAsync(SpaceId id, bool isAvailable)
    {
        var entity = await _context.Spaces.FindAsync(id.Value);
        if (entity != null)
        {
            entity.IsAvailable = isAvailable;
            await _context.SaveChangesAsync();
        }
    }
}