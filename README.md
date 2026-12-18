# Car Rental Management System

A backend REST API for managing the core operations of a car rental company, including branches, vehicles, customers, employees, rental contracts, and payments.

> **Project type:** Learning and portfolio project  
> **Backend framework:** ASP.NET Core Web API (.NET 10)  
> **Database:** Microsoft SQL Server

## Overview

The Car Rental Management System provides API endpoints for handling the main entities and workflows of a car rental business. It is organized as a layered .NET solution to separate HTTP concerns, application-level operations, data access, and domain entities.

The application includes rental workflows that calculate rental costs and update vehicle availability, as well as endpoints for managing the company's operational data.

## Features

- **Authentication:** JWT bearer-token authentication for the configured administrator account.
- **Branch management:** Maintain company branches.
- **Vehicle management:** Manage vehicles and their availability status.
- **Vehicle types:** Maintain vehicle categories and daily rental rates.
- **Customer management:** Create, retrieve, update, and manage customer records.
- **Employee management:** Manage employee records and branch associations.
- **Rental management:** Create and manage rental contracts, calculate rental costs, and update vehicle status.
- **Rental availability query:** Retrieve vehicles rented within a specified date range.
- **Payment management:** Manage payments associated with rental contracts.
- **Data access:** Entity Framework Core with SQL Server, repository-based data access, and database migrations.
- **Object mapping:** AutoMapper and DTOs for mapping between API models and domain entities.
- **API documentation:** OpenAPI document and Swagger UI in the Development environment.
- **Logging:** Serilog console and file logging.
- **API versioning:** API versioning configured with `1.0` as the default version.

## Technology Stack

| Area | Technologies |
|---|---|
| Language | C# |
| Framework | ASP.NET Core Web API, .NET 10 |
| ORM | Entity Framework Core 10 |
| Database | Microsoft SQL Server / LocalDB |
| Authentication | JWT Bearer Authentication |
| Mapping | AutoMapper |
| API documentation | OpenAPI, Swagger UI |
| Logging | Serilog |
| API capabilities | API Versioning, Newtonsoft.Json, JSON Patch |
| Data access | Repository pattern |

## Solution Structure

The solution file (`Car_Rental_Company.slnx`) contains four projects:

```text
Car-Rental-Management-System/
│
├── Car_API/
│   ├── Controllers/
│   ├── Properties/
│   ├── Program.cs
│   └── Car_API.csproj
│
├── Car_Application/
│   ├── DTOs/
│   ├── WriteDtos/
│   ├── Profiles/
│   ├── RentalService.cs
│   └── Car_Application.csproj
│
├── Car_Data/
│   ├── Migrations/
│   ├── CarRentalDbContext.cs
│   ├── IRepository.cs
│   ├── Repository.cs
│   └── Car_Infrastructure.csproj
│
├── Domain/
│   ├── Entities
│   └── Domain.csproj
│
└── Car_Rental_Company.slnx
```

### Project Responsibilities

- **Car_API:** HTTP controllers, dependency injection, middleware, authentication, API versioning, and OpenAPI configuration.
- **Car_Application:** Application services, DTOs, write models, and AutoMapper profiles.
- **Car_Data:** Entity Framework Core `DbContext`, repository implementation, SQL Server integration, and migrations.
- **Domain:** Core business entities and domain types.

## Main API Resources

The API exposes controllers for the following resources:

| Resource | Base route | Purpose |
|---|---|---|
| Authentication | `/api/Auth` | Administrator login and JWT token generation |
| Branches | `/api/Branches` | Branch operations |
| Customers | `/api/Customers` | Customer operations |
| Employees | `/api/Employees` | Employee operations |
| Payments | `/api/Payments` | Payment operations |
| Rentals | `/api/Rentals` | Rental contract operations |
| Vehicle types | `/api/VehicleTypes` | Vehicle category and rate operations |
| Vehicles | `/api/Vehicles` | Vehicle and availability operations |

### Example Requests

**Administrator login**

```http
POST /api/Auth/login
Content-Type: application/json

{
  "username": "<configured-admin-username>",
  "password": "<configured-admin-password>"
}
```

The login endpoint returns a JWT token when the configured credentials are valid.

**Get vehicles**

```http
GET /api/Vehicles
```

**Find vehicles rented during a date range**

```http
GET /api/Vehicles/rented?startDate=2026-10-01&endDate=2026-10-31
```

**Get rental contracts**

```http
GET /api/Rentals
```

For protected endpoints, send the token in the request header:

```http
Authorization: Bearer <your-jwt-token>
```

> The exact authorization requirements vary by action. Some read endpoints are explicitly configured for anonymous access.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server or SQL Server LocalDB
- Visual Studio 2026, Visual Studio 2022 with a compatible .NET 10 setup, or Visual Studio Code
- Entity Framework Core CLI (`dotnet-ef`) for applying migrations

### 1. Clone the repository

```bash
git clone https://github.com/MahmoudAlaswad188-bli/Car-Rental-Management-System.git
cd Car-Rental-Management-System
```

### 2. Configure application settings

The API reads the following configuration values:

- `ConnectionStrings:DefaultConnection`
- `AdminCredentials:Username`
- `AdminCredentials:Password`
- `JwtSettings:Key`
- `JwtSettings:Issuer`
- `JwtSettings:Audience`
- `JwtSettings:DurationInMinutes`

For local development, use .NET User Secrets rather than committing real credentials or signing keys to `appsettings.json`.

Initialize User Secrets for the API project:

```bash
dotnet user-secrets init --project Car_API/Car_API.csproj
```

Set the database connection string. The following example uses SQL Server LocalDB on Windows:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=CarRental_db;" --project Car_API/Car_API.csproj
```

Set your own local administrator credentials and JWT configuration:

```bash
dotnet user-secrets set "AdminCredentials:Username" "your-admin-username" --project Car_API/Car_API.csproj
dotnet user-secrets set "AdminCredentials:Password" "your-strong-local-password" --project Car_API/Car_API.csproj
dotnet user-secrets set "JwtSettings:Key" "replace-with-a-long-random-secret-key" --project Car_API/Car_API.csproj
dotnet user-secrets set "JwtSettings:Issuer" "CarRentalAPI" --project Car_API/Car_API.csproj
dotnet user-secrets set "JwtSettings:Audience" "CarRentalAngularClient" --project Car_API/Car_API.csproj
dotnet user-secrets set "JwtSettings:DurationInMinutes" "120" --project Car_API/Car_API.csproj
```

If you use a different SQL Server instance, replace the LocalDB connection string with the connection string for your environment.

### 3. Restore dependencies

```bash
dotnet restore Car_Rental_Company.slnx
```

### 4. Apply database migrations

Install the EF Core CLI tool if it is not already installed:

```bash
dotnet tool install --global dotnet-ef
```

Apply the existing migrations to your configured database:

```bash
dotnet ef database update --project Car_Data/Car_Infrastructure.csproj --startup-project Car_API/Car_API.csproj
```

### 5. Build the solution

```bash
dotnet build Car_Rental_Company.slnx
```

### 6. Run the API

```bash
dotnet run --project Car_API/Car_API.csproj
```

When running in the Development environment, the API maps its OpenAPI document and configures Swagger UI. Open the Swagger UI URL printed by the application (typically `/swagger`) to explore and test the endpoints.

## Database Model

The Entity Framework Core context includes the following principal entities:

- Branch
- Employee
- VehicleType
- Vehicle
- Customer
- Rental
- Payment

Entity relationships and selected column configurations are defined in `CarRentalDbContext`. Database schema changes are tracked in the `Car_Data/Migrations` directory.

## Authentication Notes

This project currently uses a configured administrator username and password to issue JWT tokens. It is a simplified authentication setup intended for a learning project; it is **not** a complete production identity and user-management system.

- Keep administrator credentials and JWT signing keys out of source control.
- Use a strong, randomly generated JWT signing key for local or deployed environments.
- Review authorization rules for every endpoint before using the API beyond a local learning environment.

## Current Scope

This repository contains the backend API only. A separate frontend client is not included. The API has a CORS policy intended to support a future client application; review and restrict allowed origins before deploying it to a public environment.

## Author

**Mahmoud Mohammed Al-Aswad**  
GitHub: [MahmoudAlaswad188-bli](https://github.com/MahmoudAlaswad188-bli)

---

This project was developed as a practical learning and portfolio project to explore ASP.NET Core Web API development, relational data modeling, Entity Framework Core, authentication, and layered application organization.
