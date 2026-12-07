using Microsoft.AspNetCore.Builder;
using Serilog;

namespace SmartMess.Configuration.DependencyInjection;

public static class WebApplicationExtensions
{
    public static void UseProjectConfiguration(this WebApplication app)
    {
        app.UseSerilogRequestLogging(); // Outside the error handler, so it logs the status the client really gets.
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
        app.UseSwaggerDocs(); // Before authorization, because the page itself needs no sign-in.
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapHealthChecks("/health").AllowAnonymous();
        app.MapControllers();
    }
}
