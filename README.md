# ECommerce API

A backend-only e-commerce API built with ASP.NET Core 9, Entity Framework Core, and PostgreSQL. Supabase may be used as the PostgreSQL host.

The API has no authentication or authorization. All endpoints, including data-changing operations, are publicly accessible; do not expose it to untrusted networks.

## Features

- Role-based and resource-based authorization
- Product and category catalog
- Cart, checkout, and order management
- Address and user profile management
- Swagger/OpenAPI documentation

## Requirements

- .NET 9 SDK
- PostgreSQL database (local or hosted)
- PostgreSQL connection string

## Run locally

Configure the database connection string and Supabase project URL using .NET user secrets or environment variables:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<postgres-connection-string>" --project ECommerce/ECommerce.csproj
dotnet user-secrets set "Supabase:ProjectUrl" "https://<project-ref>.supabase.co" --project ECommerce/ECommerce.csproj
dotnet ef database update --project ECommerce/ECommerce.csproj
dotnet run --project ECommerce/ECommerce.csproj
```

In Development, Swagger UI is available at `/swagger`.

## Project structure

```text
ECommerce/
├── Controllers/    # HTTP API endpoints
├── Data/           # EF Core DbContext
├── Migrations/     # Database migrations
├── Model/          # Entities, DTOs, and enums
└── Services/       # Application services and interfaces
```
