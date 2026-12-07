namespace SmartMess.Infrastructure.Storage.Interfaces;

public interface IFileStorage
{
    Task SaveAsync(Guid id, byte[] content);

    /// <summary>Null when the file does not exist.</summary>
    Stream? Open(Guid id);
}
