# Clean .NET 8 REST API (MySQL, JWT, Roles)

This solution implements a realistic Clean Architecture backend in .NET 8 with:

- Authentication: ASP.NET Core Identity + JWT (Bearer)
- Authorization: Role-based (Admin) and [Authorize] on resources
- Persistence: EF Core + Pomelo MySQL provider
- CRUD: Products
- Patterns: Repository, Service layer, DTOs, DI

## Projects

- WebApplication1 (API)
- WebApplication1.Application (Contracts/DTOs/Abstractions)
- WebApplication1.Domain (Entities)
- WebApplication1.Infrastructure (EF Core, Identity, Repositories, Services, DI)

## Quick start

1) Start a local MySQL 8 instance (Docker example):

```powershell
# Pull & run MySQL 8
docker run --name mysql-cleanapi -e MYSQL_ROOT_PASSWORD=yourpassword -e MYSQL_DATABASE=clean_api -p 3306:3306 -d mysql:8.0
```

2) Update `WebApplication1/appsettings.json` if you changed credentials:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=clean_api;User Id=root;Password=yourpassword;"
}
```

3) Create/update the database schema (either way works):

- via CLI (optional if you prefer automatic on startup):
```powershell
# From repo root
dotnet ef database update -p WebApplication1.Infrastructure/WebApplication1.Infrastructure.csproj -s WebApplication1/WebApplication1.csproj
```
- or let the app auto-migrate on startup (Program.cs does `Database.Migrate()`).

4) Run the API:

```powershell
# From repo root
dotnet run --project WebApplication1/WebApplication1.csproj
```

5) Open Swagger UI at:

- https://localhost:7138/swagger or http://localhost:5138/swagger (actual port shown in console)

## Auth & Roles

- On first run, the app seeds a default Admin role and user:
  - email: admin@local.test
  - password: Admin@12345

### Flow

- Register: POST /api/auth/register { email, password }
- Login: POST /api/auth/login { email, password }
  - Copy the access token from the response
- Authorize in Swagger: Click "Authorize" and paste `Bearer <token>`
- Products endpoints require authentication; create/update/delete require Admin role.

## Notes

- Connection errors usually mean MySQL isn’t running or credentials mismatch.
- Change `Jwt:Secret` in `appsettings.json` to a long random value for production.
- EF Core provider: Pomelo.EntityFrameworkCore.MySql, server version pinned to 8.0.36.

