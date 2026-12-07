namespace SmartMess.Application.Services.Implementations.Files;

/// <summary>Receipts and photos. Content is stored on disk under a random name.</summary>
public class FileService(IUnitOfWork unitOfWork, IUserContext user, TimeProvider time, IFileStorage storage) : IFileService
{
    public async Task<FileDto> SaveAsync(Stream content, string fileName, long length)
    {
        if (length is <= 0 or > FileLimits.MaxBytes) throw AppException.Invalid("The file must be smaller than 5 MB.");
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer);
        var bytes = buffer.ToArray();
        var type = DetectType(bytes) ?? throw AppException.Invalid("Upload a JPG, PNG, WebP or PDF file.");

        var name = Path.GetFileName(fileName);
        var file = new StoredFile
        {
            Id = Guid.NewGuid(),
            FileName = name.Length > 200 ? name[^200..] : name,
            ContentType = type,
            Size = bytes.Length,
            CreatedAt = time.GetUtcNow(),
            CreatedById = user.Id,
        };
        await storage.SaveAsync(file.Id, bytes);
        unitOfWork.Files.Add(file);
        await unitOfWork.SaveChangesAsync();
        return new FileDto(file.Id, file.FileName);
    }

    public async Task<(Stream Content, string ContentType)> OpenAsync(Guid id)
    {
        var file = await unitOfWork.Files.FindByIdAsync(id);
        var content = file is null ? null : storage.Open(id);
        return content is null ? throw AppException.NotFound("The file") : (content, file!.ContentType);
    }

    public async Task EnsureExistsAsync(Guid? id)
    {
        if (id is { } value && await unitOfWork.Files.FindByIdAsync(value) is null) throw AppException.Invalid("The attached file was not found.");
    }

    /// <summary>Trusts the content, not the name or the browser.</summary>
    private static string? DetectType(ReadOnlySpan<byte> b) =>
        b.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? "image/jpeg"
        : b.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ? "image/png"
        : b.Length > 12 && b.StartsWith("RIFF"u8) && b[8..].StartsWith("WEBP"u8) ? "image/webp"
        : b.StartsWith("%PDF-"u8) ? "application/pdf"
        : null;
}
