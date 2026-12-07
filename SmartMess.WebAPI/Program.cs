using System.Globalization;
using SmartMess.Configuration.DependencyInjection;

// Dates and numbers in logs and notifications must not depend on the server language.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureProjectSettings();

var app = builder.Build();
await app.ApplySqlMigrationsAsync();
await app.EnsureOwnerAsync();
app.UseProjectConfiguration();
await app.RunAsync();

public partial class Program;
