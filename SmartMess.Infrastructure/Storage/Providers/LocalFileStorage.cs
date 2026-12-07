using Microsoft.Extensions.Configuration;

namespace SmartMess.Infrastructure.Storage.Providers;

/// <summary>Keeps files on disk under their id, so a name from a browser is never used as a path.</summary>
public class LocalFileStorage(IConfiguration configuration) : IFileStorage
{
    private string Folder => Path.GetFullPath(configuration["Files:Path"] is { Length: > 0 } path ? path : "App_Data/files");

    public async Task SaveAsync(Guid id, byte[] content)
    {
        Directory.CreateDirectory(Folder);
        await File.WriteAllBytesAsync(PathOf(id), content);
    }

    public Stream? Open(Guid id) => File.Exists(PathOf(id)) ? File.OpenRead(PathOf(id)) : null;

    private string PathOf(Guid id) => Path.Combine(Folder, id.ToString("N"));
}
