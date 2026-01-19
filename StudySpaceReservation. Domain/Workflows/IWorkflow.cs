namespace StudySpaceReservation.Domain.Workflows;

public interface IWorkflow<TCommand, TEvent>
{
    TEvent Execute(TCommand command);
}