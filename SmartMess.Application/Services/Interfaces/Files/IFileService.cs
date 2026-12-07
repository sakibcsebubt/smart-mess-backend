namespace SmartMess.Application.Services.Interfaces.Files;

public interface IFileService
{
    Task<FileDto> SaveAsync(Stream content, string fileName, long length);
    Task<(Stream Content, string ContentType)> OpenAsync(Guid id);
    Task EnsureExistsAsync(Guid? id);
}
