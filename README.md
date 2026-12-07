# Smart Mess: Backend

API for meals, bazar fund, house rent, Khala salary, utility bills and monthly settlement. ASP.NET Core 10, EF Core, SQL Server, JWT. All money is calculated here.

Used by [smart-mess-frontend](https://github.com/sakibcsebubt/smart-mess-frontend) (web) and [smart-mess-mobile](https://github.com/sakibcsebubt/smart-mess-mobile) (Android and iOS).

Documentation: [business rules](docs/BUSINESS_RULES.md), [database](docs/DATABASE_DESIGN.md), [API](docs/API_DESIGN.md)

## Run

You need the .NET 10 SDK and SQL Server.

```
cd src/SmartMess.Api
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

## Change it

- `SmartMess.Data`: entities, migrations. `SmartMess.Business`: services, rules, calculations. `SmartMess.Api`: controllers, sign-in.
- Tests need SQL Server: `dotnet test`. Set `TEST_SQL` for a server other than `localhost\SQLEXPRESS`.
- New migration: `dotnet ef migrations add <Name> --project src/SmartMess.Data --startup-project src/SmartMess.Api`, or push a branch named `migration/<Name>` and download the result from GitHub Actions.
