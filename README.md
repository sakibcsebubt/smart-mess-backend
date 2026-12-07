# Smart Mess: Backend

API for meals, bazar fund, house rent, Khala salary, utility bills and monthly settlement. ASP.NET Core 10, EF Core, SQL Server, JWT. All money is calculated here.

Used by [smart-mess-frontend](https://github.com/sakibcsebubt/smart-mess-frontend) (web) and [smart-mess-mobile](https://github.com/sakibcsebubt/smart-mess-mobile) (Android and iOS).

Documentation: [business rules](docs/BUSINESS_RULES.md), [database](docs/DATABASE_DESIGN.md), [API](docs/API_DESIGN.md), [publishing](docs/PUBLISH.md)

## Run

You need the .NET 10 SDK and SQL Server.

```
cd SmartMess.WebAPI
dotnet user-secrets set "Jwt:Secret" "<at least 32 random characters>"
dotnet user-secrets set "Owner:Password" "<your owner password>"
dotnet run
```

The API starts on http://localhost:5260, and opens Swagger at http://localhost:5260/swagger. To reach it from a phone on the same network, use `dotnet run --launch-profile phone`. The first start creates the database and the account `owner`. The development settings use `localhost\SQLEXPRESS` with Windows sign-in. For another server, set `ConnectionStrings:Default` the same way.

If Windows says "An Application Control policy has blocked this file", Smart App Control is blocking programs you compile yourself. Use Docker or another machine, or decide for yourself whether to turn that protection off.

Demo data, only for an empty mess: `OWNER_PASSWORD=... DEMO_PASSWORD=... node scripts/seed-demo.mjs`

## Docker

```
docker build -t smart-mess-api .
docker run -p 5260:5260 -v mess-files:/data/files \
  -e "ConnectionStrings__Default=<connection string>" -e "Jwt__Secret=<secret>" -e "Owner__Password=<password>" smart-mess-api
```

Use HTTPS in front of it on a server.

## Architecture

| Project | What |
| --- | --- |
| `SmartMess.Domain` | Models, enums and the settlement calculation. Knows nothing else. |
| `SmartMess.Shared` | Exceptions, constants and options used by all layers |
| `SmartMess.Persistence` | DbContext, entity configurations, SQL migrations, repositories, unit of work |
| `SmartMess.Infrastructure` | Tokens, file storage, PDF and Excel export |
| `SmartMess.Application` | Requests, responses, validators, mappers and the services with the business rules |
| `SmartMess.Configuration` | Dependency injection, sign-in, error handling, startup |
| `SmartMess.WebAPI` | Controllers |
| `SmartMess.Tests` | Calculation, API, migration and layer tests |

A new feature needs a model, a configuration, a repository (added to `IUnitOfWork`), request and response types, a validator, a mapper, a service with its interface, and a controller. Repositories and services are registered by name: `IBazarService` finds `BazarService`.

## Database changes

1. Add a script to `SmartMess.Persistence/Database/Db`, for example `alter_members_add_nid.sql`. Let it check first whether the change is already there.
2. Add it at the end of `SmartMess.Persistence/Database/Changelog.yaml`.
3. Change the model and its configuration to match. A test compares both.

Scripts run in order when the API starts, each one once. The table `SchemaMigrations` remembers them with a checksum, so never change a script that has already run. If a script fails, its changes are undone and the API does not start.

## Tests

`dotnet test` needs SQL Server. Set `TEST_SQL` for a server other than `localhostSQLEXPRESS`. Every test uses its own database and deletes it afterwards.
