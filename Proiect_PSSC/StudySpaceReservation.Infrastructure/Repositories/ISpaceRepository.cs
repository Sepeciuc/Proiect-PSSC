using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Infrastructure.Repositories;

public interface ISpaceRepository
{
    Task<ISpace?> GetByIdAsync(SpaceId id);
    Task<IReadOnlyList<ISpace>> GetAllAsync();
    Task<IReadOnlyList<ISpace>> GetAvailableAsync();
    Task<IReadOnlyList<ISpace>> GetByTypeAsync(SpaceType type);
    Task<IReadOnlyList<ISpace>> GetByCapacityAsync(int minCapacity);
    Task<IReadOnlyList<ISpace>> SearchAsync(SpaceType? type, int? minCapacity, IReadOnlyCollection<EquipmentId>? requiredEquipment);
    Task<SpaceType> GetSpaceTypeAsync(SpaceId spaceId);
    Task<IReadOnlyCollection<EquipmentId>> GetSpaceEquipmentAsync(SpaceId spaceId);
    Task<ISpace> CreateAsync(ISpace space);
    Task<ISpace> UpdateAsync(ISpace space);
    Task SetAvailabilityAsync(SpaceId id, bool isAvailable);
}