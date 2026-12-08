# WorldMap API

WorldMap is an ASP.NET Core Web API for account management and role-based authorization. This version includes registration, JWT authentication, refresh-token rotation, and administrative endpoints for accounts, roles, and permissions.

## Tech stack

- .NET 10 and ASP.NET Core Web API
- Entity Framework Core and SQL Server
- FluentValidation, OpenAPI, and Swagger UI
- Serilog with optional Seq logging

## Project structure

| Project | Responsibility |
| --- | --- |
| `WorldMap.Api` | Controllers, authentication middleware, Swagger UI, and audit interception |
| `WorldMap.Application` | CQRS commands, queries, handlers, and validators organized by feature |
| `WorldMap.Domain` | Entities for accounts, roles, permissions, and authentication sessions |
| `WorldMap.Infrastructure` | EF Core persistence, migrations, seeding, and security implementations |

The solution follows Clean Architecture and uses vertical slices for application features. Controllers call handlers directly, and handlers access persistence through `IAppDbContext`.

## Run locally

Install the .NET 10 SDK and make a SQL Server instance available. Run the following commands from the folder containing `WorldMap.slnx`.

### 1. Configure development settings

In PowerShell, set the connection string for your local SQL Server instance. This example uses Windows authentication and a local default instance.

```powershell
$env:ConnectionStrings__WorldMap = 'Server=localhost;Database=WorldMap;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
$jwtKeyBytes = New-Object byte[] 32
$jwtRandom = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try {
    $jwtRandom.GetBytes($jwtKeyBytes)
    $env:Jwt__SigningKey = [Convert]::ToBase64String($jwtKeyBytes)
} finally {
    $jwtRandom.Dispose()
}
```

Keep the JWT signing key, seed passwords, and any SMTP, Seq, or database credentials in local or deployment configuration. Exclude any `appsettings.Development.json` that holds local credentials from Git.

### 2. Start the API

```powershell
dotnet restore WorldMap.slnx
dotnet dev-certs https --trust
dotnet run --project WorldMap.Api --launch-profile https
```

In Development, startup applies pending EF Core migrations and seeds the built-in roles and permissions. Development accounts are optional and require local configuration under `Seed:DevelopmentAccounts:ByRole` with `Seed:DevelopmentAccounts:Enabled` set to `true`.

- [Swagger UI](https://localhost:7213/swagger)
- [OpenAPI document](https://localhost:7213/openapi/v1.json)

## Try the authentication flow

1. Call `POST /api/auth/register` with an `email` and `password`.
2. Call `POST /api/auth/login` with the same credentials. The response contains an `accessToken` and a `refreshToken`.
3. Use **Authorize** in Swagger UI and paste the access token to call protected endpoints. Administrative endpoints also require the relevant permissions.
4. Call `POST /api/auth/refresh` with a JSON body containing `refreshToken`. Keep both new tokens from the response for subsequent requests.
5. Call `POST /api/auth/logout` with a bearer access token to end the current session.

## API areas

| Area | Routes |
| --- | --- |
| Authentication | `/api/auth/register`, `/api/auth/login`, `/api/auth/refresh`, `/api/auth/logout` |
| Account security | `/api/auth/password/change`, `/api/auth/email/change/request` |
| Account administration | `/api/admin/accounts` |
| Roles and permissions | `/api/admin/roles`, `/api/admin/permissions` |
| Account role assignments | `/api/admin/account-roles`, `/api/admin/accounts/{accountId}/roles` |
| Role permission assignments | `/api/admin/role-permissions`, `/api/admin/roles/{roleId}/permissions` |

See Swagger UI for request schemas, supported filters and pagination parameters, and available soft-delete and restore operations.
