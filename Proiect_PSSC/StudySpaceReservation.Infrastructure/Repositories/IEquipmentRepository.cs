using StudySpaceReservation.Domain.Entities.Equipment;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Infrastructure.Repositories;

public interface IEquipmentRepository
{
    Task<IEquipment?> GetByIdAsync(EquipmentId id);
    Task<IReadOnlyList<IEquipment>> GetAllAsync();
    Task<IReadOnlyList<IEquipment>> GetAvailableAsync();
    Task<IReadOnlyList<IEquipment>> GetByTypeAsync(EquipmentType type);
    Task<IReadOnlyList<IEquipment>> GetBySpaceAsync(SpaceId spaceId);
    Task<IEquipment> CreateAsync(IEquipment equipment);
    Task<IEquipment> UpdateAsync(IEquipment equipment);
    Task SetAvailabilityAsync(EquipmentId id, bool isAvailable);
}