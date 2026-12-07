namespace SmartMess.Application.Dto.Response.Activities;

public record PageDto<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
