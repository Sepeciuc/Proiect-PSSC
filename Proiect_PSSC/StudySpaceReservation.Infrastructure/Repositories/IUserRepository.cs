using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Infrastructure.Repositories;

public interface IUserRepository
{
    Task<IUser?> GetByIdAsync(UserId id);
    Task<IUser?> GetByEmailAsync(string email);
    Task<IReadOnlyList<IUser>> GetAllAsync();
    Task<IReadOnlyList<IUser>> GetByRoleAsync(string role);
    Task<IUser> CreateAsync(IUser user);
    Task<IUser> UpdateAsync(IUser user);
    Task UpdateStatisticsAsync(UserId userId, UserStatistics statistics);
    Task<UserStatistics?> GetStatisticsAsync(UserId userId);
    Task<bool> IsBlockedAsync(UserId userId);
    Task BlockUserAsync(UserId userId, DateTime blockedUntil, string reason);
    Task UnblockUserAsync(UserId userId);
}