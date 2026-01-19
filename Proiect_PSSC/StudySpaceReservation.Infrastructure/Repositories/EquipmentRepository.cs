using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Domain.Entities.Equipment;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Mappers;

namespace StudySpaceReservation.Infrastructure.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private readonly StudySpaceDbContext _context;

    public EquipmentRepository(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task<IEquipment?> GetByIdAsync(EquipmentId id)
    {
        var entity = await _context.Equipment.FindAsync(id.Value);
        return entity == null ? null : EquipmentMapper.ToDomain(entity);
    }

    public async Task<IReadOnlyList<IEquipment>> GetAllAsync()
    {
        var entities = await _context.Equipment.ToListAsync();
        return entities.Select(EquipmentMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IEquipment>> GetAvailableAsync()
    {
        var entities = await _context.Equipment
            .Where(e => e.IsAvailable)
            .ToListAsync();

        return entities.Select(EquipmentMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IEquipment>> GetByTypeAsync(EquipmentType type)
    {
        var typeString = type.ToString();
        var entities = await _context.Equipment
            .Where(e => e.Type == typeString)
            .ToListAsync();

        return entities.Select(EquipmentMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IEquipment>> GetBySpaceAsync(SpaceId spaceId)
    {
        var entities = await _context.SpaceEquipments
            .Where(se => se.SpaceId == spaceId.Value)
            .Include(se => se.Equipment)
            .Select(se => se.Equipment)
            .ToListAsync();

        return entities.Select(EquipmentMapper.ToDomain).ToList();
    }

    public async Task<IEquipment> CreateAsync(IEquipment equipment)
    {
        var entity = EquipmentMapper.ToEntity(equipment);
        _context.Equipment.Add(entity);
        await _context.SaveChangesAsync();

        return EquipmentMapper.ToDomain(entity);
    }

    public async Task<IEquipment> UpdateAsync(IEquipment equipment)
    {
        var entity = EquipmentMapper.ToEntity(equipment);
        _context.Equipment.Update(entity);
        await _context.SaveChangesAsync();

        return equipment;
    }

    public async Task SetAvailabilityAsync(EquipmentId id, bool isAvailable)
    {
        var entity = await _context.Equipment.FindAsync(id.Value);
        if (entity != null)
        {
            entity.IsAvailable = isAvailable;
            await _context.SaveChangesAsync();
        }
    }
}