namespace StudySpaceReservation.Domain.Operations.Base;

public abstract class DomainOperation<TEntity> : IOperation<TEntity>
{
    public abstract TEntity Transform(TEntity entity);
}