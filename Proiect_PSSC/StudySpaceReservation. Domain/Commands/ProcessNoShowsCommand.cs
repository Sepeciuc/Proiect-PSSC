namespace StudySpaceReservation.Domain.Commands;

public record ProcessNoShowsCommand(
    DateTime CurrentTime
);