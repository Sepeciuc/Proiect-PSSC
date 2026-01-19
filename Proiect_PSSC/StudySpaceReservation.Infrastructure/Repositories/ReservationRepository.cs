using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Infrastructure.Mappers;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.Operations.Reservation;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly StudySpaceDbContext _context;

    public ReservationRepository(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task<IReservation?> GetByIdAsync(ReservationId id)
    {
        var entity = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Include(r => r.User)
            .Include(r => r.Space)
            .FirstOrDefaultAsync(r => r.Id == id.Value);

        return entity == null ? null : ReservationMapper.ToDomain(entity);
    }

    public async Task<IReservation?> GetByConfirmationCodeAsync(string confirmationCode)
    {
        var entity = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .FirstOrDefaultAsync(r => r.ConfirmationCode == confirmationCode);

        return entity == null ? null : ReservationMapper.ToDomain(entity);
    }

    public async Task<IReadOnlyList<IReservation>> GetByUserAsync(UserId userId)
    {
        var entities = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Include(r => r.Space)
            .Where(r => r.UserId == userId.Value)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return entities.Select(ReservationMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IReservation>> GetBySpaceAsync(SpaceId spaceId)
    {
        var entities = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Where(r => r.SpaceId == spaceId.Value)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return entities.Select(ReservationMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IReservation>> GetByStatusAsync(ReservationStatus status)
    {
        var statusString = status.ToString();
        var entities = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Include(r => r.User)
            .Include(r => r.Space)
            .Where(r => r.Status == statusString)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return entities.Select(ReservationMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IReservation>> GetPendingApprovalsAsync()
    {
        var entities = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Include(r => r.User)
            .Include(r => r.Space)
            .Where(r => r.Status == ReservationStatus.Pending.ToString() && r.RequiresApproval)
            .OrderBy(r => r.StartTime)
            .ToListAsync();

        return entities.Select(ReservationMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IReservation>> GetUpcomingAsync(DateTime from, DateTime to)
    {
        var confirmedStatus = ReservationStatus.Confirmed.ToString();
        var entities = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Include(r => r.User)
            .Include(r => r.Space)
            .Where(r => r.Status == confirmedStatus &&
                        r.StartTime >= from &&
                        r.StartTime <= to)
            .OrderBy(r => r.StartTime)
            .ToListAsync();

        return entities.Select(ReservationMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<IReservation>> GetConfirmedWithoutCheckInAsync(DateTime checkInWindowEnd)
    {
        var confirmedStatus = ReservationStatus.Confirmed.ToString();
        var entities = await _context.Reservations
            .Include(r => r.ReservationEquipments)
            .Include(r => r.User)
            .Where(r => r.Status == confirmedStatus &&
                        r.CheckedInAt == null &&
                        r.StartTime.AddMinutes(15) < checkInWindowEnd)
            .ToListAsync();

        return entities.Select(ReservationMapper.ToDomain).ToList();
    }

    public async Task<bool> IsSpaceAvailableAsync(SpaceId spaceId, TimeSlot timeSlot, ReservationId? excludeReservationId = null)
    {
        var activeStatuses = new[]
        {
            ReservationStatus.Pending.ToString(),
            ReservationStatus.Confirmed.ToString(),
            ReservationStatus.CheckedIn.ToString()
        };

        var query = _context.Reservations
            .Where(r => r.SpaceId == spaceId.Value &&
                        activeStatuses.Contains(r.Status) &&
                        r.StartTime < timeSlot.EndTime &&
                        r.EndTime > timeSlot.StartTime);

        if (excludeReservationId != null)
        {
            query = query.Where(r => r.Id != excludeReservationId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<int> GetUserDailyUsageAsync(UserId userId, SpaceType spaceType, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        var spaceTypeString = spaceType.ToString();

        var completedStatuses = new[]
        {
            ReservationStatus.Confirmed.ToString(),
            ReservationStatus.CheckedIn.ToString(),
            ReservationStatus.Completed.ToString()
        };

        var reservations = await _context.Reservations
            .Include(r => r.Space)
            .Where(r => r.UserId == userId.Value &&
                        r.Space.Type == spaceTypeString &&
                        completedStatuses.Contains(r.Status) &&
                        r.StartTime >= startOfDay &&
                        r.StartTime < endOfDay)
            .Select(r => new { r.StartTime, r.EndTime })
            .ToListAsync();

        return reservations.Sum(r => (int)(r.EndTime - r.StartTime).TotalMinutes);
    }

    public async Task<IReservation> CreateAsync(IReservation reservation)
    {
        var entity = ReservationMapper.ToEntity(reservation);
        entity.CreatedAt = DateTime.UtcNow;

        _context.Reservations.Add(entity);
        await _context.SaveChangesAsync();

        return ReservationMapper.ToDomain(entity);
    }

    public async Task<IReservation> UpdateAsync(IReservation reservation)
    {
        var entity = await _context.Reservations.FindAsync(GetReservationId(reservation).Value);
        if (entity == null)
            throw new InvalidOperationException("Reservation not found");

        ReservationMapper.UpdateEntity(entity, reservation);
        await _context.SaveChangesAsync();

        return reservation;
    }

    public async Task<IReadOnlyCollection<ReservationRule>> GetReservationRulesAsync()
    {
        var entities = await _context.ReservationRules
            .Where(r => r.IsActive)
            .ToListAsync();

        return entities.Select(e => new ReservationRule(
            Enum.Parse<SpaceType>(e.SpaceType, true),
            e.MaxDurationMinutes,
            e.RequiresApprovalAfterMinutes
        )).ToList();
    }

    public async Task AddReservationEquipmentAsync(ReservationId reservationId, IReadOnlyCollection<EquipmentId> equipmentIds)
    {
        foreach (var equipmentId in equipmentIds)
        {
            var entity = new ReservationEquipmentEntity
            {
                ReservationId = reservationId.Value,
                EquipmentId = equipmentId.Value
            };
            _context.ReservationEquipments.Add(entity);
        }

        await _context.SaveChangesAsync();
    }

    private static ReservationId GetReservationId(IReservation reservation)
    {
        return reservation switch
        {
            Reservation.UnvalidatedReservation r => r.Id,
            Reservation.ValidatedReservation r => r.Id,
            Reservation.PendingApprovalReservation r => r.Id,
            Reservation.ConfirmedReservation r => r.Id,
            Reservation.CheckedInReservation r => r.Id,
            Reservation.CompletedReservation r => r.Id,
            Reservation.CancelledReservation r => r.Id,
            Reservation.NoShowReservation r => r.Id,
            Reservation.InvalidReservation r => r.Id,
            _ => throw new InvalidOperationException("Unknown reservation type")
        };
    }
}