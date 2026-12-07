namespace SmartMess.Application.Dto.Request.Bazar;

public record BazarQuery(string? Month, DateOnly? From, DateOnly? To, int? CategoryId, int? MemberId, string? Search);
