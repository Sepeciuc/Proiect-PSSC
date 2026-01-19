using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.Operations.Reservation;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Infrastructure.Repositories;

public interface IReservationRepository
{
    Task<IReservation?> GetByIdAsync(ReservationId id);
    Task<IReservation?> GetByConfirmationCodeAsync(string confirmationCode);
    Task<IReadOnlyList<IReservation>> GetByUserAsync(UserId userId);
    Task<IReadOnlyList<IReservation>> GetBySpaceAsync(SpaceId spaceId);
    Task<IReadOnlyList<IReservation>> GetByStatusAsync(ReservationStatus status);
    Task<IReadOnlyList<IReservation>> GetPendingApprovalsAsync();
    Task<IReadOnlyList<IReservation>> GetUpcomingAsync(DateTime from, DateTime to);
    Task<IReadOnlyList<IReservation>> GetConfirmedWithoutCheckInAsync(DateTime checkInWindowEnd);
    Task<bool> IsSpaceAvailableAsync(SpaceId spaceId, TimeSlot timeSlot, ReservationId? excludeReservationId = null);
    Task<int> GetUserDailyUsageAsync(UserId userId, SpaceType spaceType, DateTime date);
    Task<IReservation> CreateAsync(IReservation reservation);
    Task<IReservation> UpdateAsync(IReservation reservation);
    Task<IReadOnlyCollection<ReservationRule>> GetReservationRulesAsync();
    Task AddReservationEquipmentAsync(ReservationId reservationId, IReadOnlyCollection<EquipmentId> equipmentIds);
}