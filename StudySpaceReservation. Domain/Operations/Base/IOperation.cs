namespace StudySpaceReservation.Domain.Operations.Base;

public interface IOperation<TEntity>
{
    TEntity Transform(TEntity entity);
}