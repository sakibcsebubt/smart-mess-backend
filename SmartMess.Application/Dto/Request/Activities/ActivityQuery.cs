namespace SmartMess.Application.Dto.Request.Activities;

public record ActivityQuery(string? Module, LogAction? Action, DateOnly? From, DateOnly? To, string? Search, int Page = 1);
