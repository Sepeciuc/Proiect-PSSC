using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.Reservation;

public interface IReservation
{
    ReservationId Id { get; }
}