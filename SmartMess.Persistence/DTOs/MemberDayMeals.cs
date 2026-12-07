namespace SmartMess.Persistence.DTOs;

public record MemberDayMeals(int MemberId, DateOnly Date, decimal Quantity);
