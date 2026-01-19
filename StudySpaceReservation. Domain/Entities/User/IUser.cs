using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;

namespace StudySpaceReservation.Domain.Entities.User;

public interface IUser
{
    UserId Id { get; }
}