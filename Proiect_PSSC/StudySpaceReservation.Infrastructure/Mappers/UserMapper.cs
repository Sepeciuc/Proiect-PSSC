using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Mappers;

public static class UserMapper
{
    public static IUser ToDomain(UserEntity entity)
    {
        var userId = UserId.Parse(entity.Id);
        var email = EmailAddress.Parse(entity.Email);
        var role = Enum.Parse<UserRole>(entity.Role, true);

        var statistics = entity.Statistics != null
            ? new UserStatistics(
                entity.Statistics.TotalReservations,
                entity.Statistics.CompletedReservations,
                entity.Statistics.CancelledReservations,
                entity.Statistics.NoShowCount,
                entity.Statistics.LastNoShowAt)
            : UserStatistics.Empty;

        if (entity.Statistics?.IsBlocked == true && entity.Statistics.BlockedUntil > DateTime.UtcNow)
        {
            return new User.BlockedUser(
                userId,
                email,
                entity.Name,
                role,
                entity.CreatedAt,
                entity.Statistics.BlockedUntil!.Value,
                "Multiple no-shows",
                statistics
            );
        }

        if (!entity.IsActive)
        {
            return new User.InvalidUser(
                userId,
                new[] { "User is not active" }
            );
        }

        return new User.ActiveUser(
            userId,
            email,
            entity.Name,
            role,
            entity.CreatedAt,
            statistics
        );
    }

    public static UserEntity ToEntity(IUser user)
    {
        return user switch
        {
            User.ValidatedUser v => new UserEntity
            {
                Id = v.Id.Value,
                Email = v.Email.Value,
                Name = v.Name,
                Role = v.Role.ToString(),
                CreatedAt = v.CreatedAt,
                IsActive = v.IsActive
            },
            User.ActiveUser a => new UserEntity
            {
                Id = a.Id.Value,
                Email = a.Email.Value,
                Name = a.Name,
                Role = a.Role.ToString(),
                CreatedAt = a.CreatedAt,
                IsActive = true
            },
            User.BlockedUser b => new UserEntity
            {
                Id = b.Id.Value,
                Email = b.Email.Value,
                Name = b.Name,
                Role = b.Role.ToString(),
                CreatedAt = b.CreatedAt,
                IsActive = true
            },
            User.UnvalidatedUser u => new UserEntity
            {
                Id = u.Id.Value,
                Email = u.Email,
                Name = u.Name,
                Role = u.Role,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            _ => throw new InvalidOperationException($"Cannot map {user.GetType().Name} to entity")
        };
    }
}