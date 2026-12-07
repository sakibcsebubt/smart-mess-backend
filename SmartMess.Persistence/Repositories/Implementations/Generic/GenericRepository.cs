namespace SmartMess.Persistence.Repositories.Implementations.Generic;

public abstract class GenericRepository<TEntity>(SmartMessDbContext db) : IGenericRepository<TEntity> where TEntity : class
{
    protected SmartMessDbContext Db { get; } = db;

    public async Task<TEntity?> FindByIdAsync(object id) => await Db.Set<TEntity>().FindAsync(id);

    public void Add(TEntity entity) => Db.Set<TEntity>().Add(entity);
}
