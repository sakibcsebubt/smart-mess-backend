namespace SmartMess.Persistence.Repositories.Interfaces.Settings;

public interface ISystemSettingsRepository : IGenericRepository<SystemSettings>
{
    Task<SystemSettings> GetAsync();
    /// <summary>Tracked, for changing the settings.</summary>
    Task<SystemSettings> FindAsync();
}
