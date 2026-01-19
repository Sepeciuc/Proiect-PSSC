using StudySpaceReservation.Domain.Entities.Penalty;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Infrastructure.Repositories;

public interface IPenaltyRepository
{
    Task<IPenalty?> GetByIdAsync(PenaltyId id);
    Task<IReadOnlyList<IPenalty>> GetByUserAsync(UserId userId);
    Task<IReadOnlyList<IPenalty>> GetActiveByUserAsync(UserId userId);
    Task<IReadOnlyList<IPenalty>> GetExpiredPenaltiesAsync(DateTime currentTime);
    Task<IPenalty> CreateAsync(IPenalty penalty);
    Task<IPenalty> UpdateAsync(IPenalty penalty);
    Task DeactivateAsync(PenaltyId id);
}