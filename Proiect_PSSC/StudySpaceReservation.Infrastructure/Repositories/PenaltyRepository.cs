using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Infrastructure.Mappers;
using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Database;

namespace StudySpaceReservation.Infrastructure.Repositories;

public class PenaltyRepository : IPenaltyRepository
{
    private readonly StudySpaceDbContext _context;

    public PenaltyRepository(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task<IPenalty?> GetByIdAsync(PenaltyId id)
    {
        var entity = await _context.Penalties.FindAsync(id.Value);
        return entity == null ? null : PenaltyMapper.ToDomain(entity);
    }

    public async Task<IReadOnlyList<IPenalty>> GetByUserAsync(UserId userId)
    {
        var entities = await _context.Penalties
            .Where(p => p.UserId == userId.Value)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return entities.Select(PenaltyMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IPenalty>> GetActiveByUserAsync(UserId userId)
    {
        var entities = await _context.Penalties
            .Where(p => p.UserId == userId.Value && p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return entities.Select(PenaltyMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IPenalty>> GetExpiredPenaltiesAsync(DateTime currentTime)
    {
        var entities = await _context.Penalties
            .Where(p => p.IsActive && p.EndDate <= currentTime)
            .ToListAsync();

        return entities.Select(PenaltyMapper.ToDomain).ToList();
    }

    public async Task<IPenalty> CreateAsync(IPenalty penalty)
    {
        var entity = PenaltyMapper.ToEntity(penalty);
        entity.CreatedAt = DateTime.UtcNow;

        _context.Penalties.Add(entity);
        await _context.SaveChangesAsync();

        return PenaltyMapper.ToDomain(entity);
    }

    public async Task<IPenalty> UpdateAsync(IPenalty penalty)
    {
        var entity = PenaltyMapper.ToEntity(penalty);
        _context.Penalties.Update(entity);
        await _context.SaveChangesAsync();

        return penalty;
    }

    public async Task DeactivateAsync(PenaltyId id)
    {
        var entity = await _context.Penalties.FindAsync(id.Value);
        if (entity != null)
        {
            entity.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }
}