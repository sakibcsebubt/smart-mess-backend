using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace SmartMess.Configuration.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static void ConfigureProjectSettings(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        services.AddSerilog((provider, log) => log.ReadFrom.Configuration(builder.Configuration).ReadFrom.Services(provider));
        services.AddDbContext<SmartMessDbContext>((provider, options) =>
            options.UseSqlServer(provider.GetRequiredService<IConfiguration>().GetConnectionString("Default")));

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();
        services.AddScoped<MessContext>();
        services.AddScoped<Recorder>();
        services.AddByConvention(typeof(UnitOfWork).Assembly);
        services.AddByConvention(typeof(ReportExporter).Assembly);
        services.AddByConvention(typeof(MessContext).Assembly);
        services.AddValidatorsFromAssembly(typeof(MessContext).Assembly);

        services.AddJwtAuthentication();
        services.AddSwaggerDocs();
        services.AddHealthChecks();
        services.AddControllers(options => options.Filters.Add<ValidationFilter>())
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    }
}
