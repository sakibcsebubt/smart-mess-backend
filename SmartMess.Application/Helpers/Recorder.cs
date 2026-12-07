using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartMess.Application.Helpers;

/// <summary>Runs writes in one serialized transaction together with their log entries and notifications.</summary>
public class Recorder(IUnitOfWork unitOfWork, IUserContext user, TimeProvider time)
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public Task<T> WriteAsync<T>(Func<Task<T>> work) => unitOfWork.ExecuteAsync(work);

    public Task WriteAsync(Func<Task> work) => WriteAsync(async () => { await work(); return true; });

    public void Log(string module, LogAction action, object? id, string summary, object? before = null, object? after = null, string? reason = null) =>
        unitOfWork.Activities.Add(new ActivityLog
        {
            At = time.GetUtcNow(),
            UserId = user.Id,
            UserName = user.Name,
            Module = module,
            Action = action,
            EntityId = id?.ToString(),
            Summary = summary.Length > 300 ? summary[..297] + "..." : summary,
            OldValues = before is null ? null : JsonSerializer.Serialize(before, Json),
            NewValues = after is null ? null : JsonSerializer.Serialize(after, Json),
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
        });

    public void Notify(int userId, NotificationType type, string title, string body) =>
        unitOfWork.Notifications.Add(new Notification { UserId = userId, Type = type, Title = title, Body = body, CreatedAt = time.GetUtcNow() });

    public async Task NotifyMemberAsync(int memberId, NotificationType type, string title, string body)
    {
        var userId = await unitOfWork.Users.GetActiveIdByMemberAsync(memberId);
        if (userId is { } id) Notify(id, type, title, body);
    }

    public async Task NotifyEveryoneAsync(NotificationType type, string title, string body)
    {
        foreach (var id in await unitOfWork.Users.GetActiveIdsAsync())
            Notify(id, type, title, body);
    }

    public static string RequireReason(string? reason) =>
        string.IsNullOrWhiteSpace(reason) ? throw AppException.Invalid("Please give a reason.")
        : reason.Trim().Length > 300 ? throw AppException.Invalid("The reason is too long.")
        : reason.Trim();
}
