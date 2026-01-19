namespace StudySpaceReservation.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public class InvalidEmailException : DomainException
{
    public InvalidEmailException(string email)
        : base($"Invalid email format: '{email}'") { }
}

public class InvalidDurationException : DomainException
{
    public InvalidDurationException(int minutes)
        : base($"Invalid duration: {minutes} minutes.  Duration must be positive and not exceed 480 minutes.") { }
}

public class InvalidCapacityException : DomainException
{
    public InvalidCapacityException(int capacity)
        : base($"Invalid capacity:  {capacity}. Capacity must be between 1 and 100.") { }
}

public class InvalidTimeSlotException : DomainException
{
    public InvalidTimeSlotException(string reason)
        : base($"Invalid time slot: {reason}") { }
}

public class InvalidUserIdException : DomainException
{
    public InvalidUserIdException(string id)
        : base($"Invalid user ID: '{id}'") { }
}

public class InvalidSpaceIdException : DomainException
{
    public InvalidSpaceIdException(string id)
        : base($"Invalid space ID: '{id}'") { }
}

public class InvalidEquipmentIdException : DomainException
{
    public InvalidEquipmentIdException(string id)
        : base($"Invalid equipment ID: '{id}'") { }
}

public class InvalidReservationIdException : DomainException
{
    public InvalidReservationIdException(string id)
        : base($"Invalid reservation ID: '{id}'") { }
}

public class InvalidPenaltyIdException : DomainException
{
    public InvalidPenaltyIdException(string id)
        : base($"Invalid penalty ID: '{id}'") { }
}

public class ReservationRuleViolationException : DomainException
{
    public ReservationRuleViolationException(string rule)
        : base($"Reservation rule violated: {rule}") { }
}

public class UserBlockedException : DomainException
{
    public UserBlockedException(DateTime blockedUntil)
        : base($"User is blocked until {blockedUntil: yyyy-MM-dd HH:mm}") { }
}