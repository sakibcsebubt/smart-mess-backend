namespace SmartMess.Persistence.DTOs;

public record BazarFilter(DateOnly From, DateOnly To, int? CategoryId, int? MemberId, string? Search);
