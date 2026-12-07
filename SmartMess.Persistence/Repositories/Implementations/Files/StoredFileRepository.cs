namespace SmartMess.Persistence.Repositories.Implementations.Files;

public class StoredFileRepository(SmartMessDbContext db) : GenericRepository<StoredFile>(db), IStoredFileRepository;
