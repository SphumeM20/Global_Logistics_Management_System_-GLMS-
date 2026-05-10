# Global Logistics Management System (GLMS)

Enterprise-grade ASP.NET Core solution for **TechMove Logistics**.

This repository contains both assignment stages:

- **Part 2 Monolith Prototype**: `src/Part2.GLMS.Monolith`
- **Part 3 Modernised SOA**:
  - Backend API: `src/GLMS.Api`
  - Frontend MVC client: `src/GLMS.Mvc`
  - Shared domain/business logic: `src/GLMS.Domain`
- **Automated tests**: `tests/GLMS.Tests`
- **Docker Compose deployment**: `docker-compose.yml`
- **SQL migration script**: `database/001_initial_schema.sql`
- **Reports**: `docs/Part1_Enterprise_Analysis_Architecture_Report.pdf` and `docs/Part3_Technical_Reflection_Report.pdf`

## Recommended setup

Install:

- Visual Studio 2022
- .NET 8 SDK
- Docker Desktop
- SQL Server Developer Edition or use Docker SQL Server

## Run Part 2: Monolith Prototype

```powershell
cd src\Part2.GLMS.Monolith
dotnet restore
dotnet run
```

Open the URL shown in the terminal.

## Run Part 3: API + MVC locally

Terminal 1:

```powershell
cd src\GLMS.Api
dotnet restore
dotnet run
```

Terminal 2:

```powershell
cd src\GLMS.Mvc
dotnet restore
dotnet run
```

Default API login used by the MVC client:

- Username: `admin`
- Password: `Admin@123`

Swagger will be available from the API project at `/swagger`.

## Database scripts

The applications auto-create the development database schema on first run. The assignment SQL migration script is also provided at `database/001_initial_schema.sql`.

## Run tests

```powershell
dotnet test
```

The tests cover:

- USD to ZAR currency calculation
- PDF-only file validation
- API integration test for `GET /api/contracts`

## Run with Docker Compose

From the repository root:

```powershell
docker compose up --build
```

Containers:

- `sql-server-db` - SQL Server database
- `glms-backend-api` - ASP.NET Core Web API
- `glms-frontend-web` - ASP.NET Core MVC frontend

URLs:

- MVC frontend: http://localhost:8080
- API Swagger: http://localhost:8081/swagger

## Evidence you still need to capture for submission

The code and documents are provided, but you must run the solution on your own machine and capture:

1. Test Explorer screenshot showing all tests passing.
2. Docker Desktop screenshot showing all three containers running.
3. Browser screenshots showing contracts, contract creation with PDF upload, service request creation, and Swagger.
4. Your GitHub link submitted on ARC.
5. A video walkthrough explaining the application flow.

See `docs/Screenshots_To_Capture.md` and `docs/Video_Submission_Script.md`.
