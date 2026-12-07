namespace SmartMess.Persistence.Repositories.Implementations.Settings;

public class SystemSettingsRepository(SmartMessDbContext db) : GenericRepository<SystemSettings>(db), ISystemSettingsRepository
{
    public Task<SystemSettings> GetAsync() =>
        Db.SystemSettings.AsNoTracking().SingleAsync();

    public Task<SystemSettings> FindAsync() =>
        Db.SystemSettings.SingleAsync();
}
