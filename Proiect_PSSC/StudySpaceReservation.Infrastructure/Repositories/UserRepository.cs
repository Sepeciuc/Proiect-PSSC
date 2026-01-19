using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Mappers;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly StudySpaceDbContext _context;

    public UserRepository(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task<IUser?> GetByIdAsync(UserId id)
    {
        var entity = await _context.Users
            .Include(u => u.Statistics)
            .FirstOrDefaultAsync(u => u.Id == id.Value);

        return entity == null ? null : UserMapper.ToDomain(entity);
    }

    public async Task<IUser?> GetByEmailAsync(string email)
    {
        var entity = await _context.Users
            .Include(u => u.Statistics)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        return entity == null ? null : UserMapper.ToDomain(entity);
    }

    public async Task<IReadOnlyList<IUser>> GetAllAsync()
    {
        var entities = await _context.Users
            .Include(u => u.Statistics)
            .ToListAsync();

        return entities.Select(UserMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IUser>> GetByRoleAsync(string role)
    {
        var entities = await _context.Users
            .Include(u => u.Statistics)
            .Where(u => u.Role == role)
            .ToListAsync();

        return entities.Select(UserMapper.ToDomain).ToList();
    }

    public async Task<IUser> CreateAsync(IUser user)
    {
        var entity = UserMapper.ToEntity(user);
        entity.CreatedAt = DateTime.UtcNow;

        _context.Users.Add(entity);

        // Create statistics for the user
        var statistics = new UserStatisticsEntity
        {
            UserId = entity.Id,
            TotalReservations = 0,
            CompletedReservations = 0,
            CancelledReservations = 0,
            NoShowCount = 0,
            IsBlocked = false
        };
        _context.UserStatistics.Add(statistics);

        await _context.SaveChangesAsync();

        entity.Statistics = statistics;
        return UserMapper.ToDomain(entity);
    }

    public async Task<IUser> UpdateAsync(IUser user)
    {
        var entity = UserMapper.ToEntity(user);
        _context.Users.Update(entity);
        await _context.SaveChangesAsync();

        return user;
    }

    public async Task UpdateStatisticsAsync(UserId userId, UserStatistics statistics)
    {
        var entity = await _context.UserStatistics.FindAsync(userId.Value);
        if (entity == null)
        {
            entity = new UserStatisticsEntity { UserId = userId.Value };
            _context.UserStatistics.Add(entity);
        }

        entity.TotalReservations = statistics.TotalReservations;
        entity.CompletedReservations = statistics.CompletedReservations;
        entity.CancelledReservations = statistics.CancelledReservations;
        entity.NoShowCount = statistics.NoShowCount;
        entity.LastNoShowAt = statistics.LastNoShowAt;

        await _context.SaveChangesAsync();
    }

    public async Task<UserStatistics?> GetStatisticsAsync(UserId userId)
    {
        var entity = await _context.UserStatistics.FindAsync(userId.Value);
        if (entity == null) return null;

        return new UserStatistics(
            entity.TotalReservations,
            entity.CompletedReservations,
            entity.CancelledReservations,
            entity.NoShowCount,
            entity.LastNoShowAt
        );
    }

    public async Task<bool> IsBlockedAsync(UserId userId)
    {
        var stats = await _context.UserStatistics.FindAsync(userId.Value);
        if (stats == null) return false;

        return stats.IsBlocked && stats.BlockedUntil > DateTime.UtcNow;
    }

    public async Task BlockUserAsync(UserId userId, DateTime blockedUntil, string reason)
    {
        var stats = await _context.UserStatistics.FindAsync(userId.Value);
        if (stats == null)
        {
            stats = new UserStatisticsEntity { UserId = userId.Value };
            _context.UserStatistics.Add(stats);
        }

        stats.IsBlocked = true;
        stats.BlockedUntil = blockedUntil;

        await _context.SaveChangesAsync();
    }

    public async Task UnblockUserAsync(UserId userId)
    {
        var stats = await _context.UserStatistics.FindAsync(userId.Value);
        if (stats != null)
        {
            stats.IsBlocked = false;
            stats.BlockedUntil = null;
            stats.NoShowCount = 0;
            await _context.SaveChangesAsync();
        }
    }
}