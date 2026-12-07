namespace SmartMess.Persistence.Repositories.Interfaces.Generic;

public interface IGenericRepository<TEntity> where TEntity : class
{
    /// <summary>The entity is tracked, so changes to it are saved by the unit of work.</summary>
    Task<TEntity?> FindByIdAsync(object id);
    void Add(TEntity entity);
}
