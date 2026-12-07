namespace SmartMess.Persistence.DTOs;

public record ActivityFilter(string? Module, LogAction? Action, DateTimeOffset? From, DateTimeOffset? Before, string? Search);
