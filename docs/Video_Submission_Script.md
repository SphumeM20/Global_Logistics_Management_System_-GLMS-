# GLMS Video Submission Script

Use this as your speaking guide.

## 1. Introduction

"This project is the Global Logistics Management System for TechMove Logistics. It replaces fragmented spreadsheets and manual communication with a centralised enterprise platform for clients, contracts, service requests, signed agreements, financial conversion and workflow validation."

## 2. Part 1 Architecture

Show the Part 1 PDF report. Explain that TOGAF ADM was used to structure the project, with business, data, application and technology architecture phases.

Mention the three GoF design patterns:

- Strategy Pattern for contract validation by status.
- Factory Method Pattern for service request creation.
- Observer Pattern for contract status notifications.

## 3. Part 2 Monolith

Run `src/Part2.GLMS.Monolith`.

Show:

- Clients page.
- Contracts page.
- Search/filter by status and dates.
- Create Contract page with PDF upload.
- Service Request page.
- USD to ZAR auto calculation.
- Attempting to create a service request for an invalid contract is blocked.

## 4. Unit Tests

Show Visual Studio Test Explorer.

Explain:

- Currency conversion test verifies business calculation.
- File validation test verifies `.exe` uploads are rejected and only `.pdf` is accepted.

## 5. Part 3 API and MVC Client

Run the API and MVC project.

Show Swagger:

- Login endpoint.
- GET contracts endpoint.
- POST contracts endpoint.
- PATCH contract status endpoint.

Explain that the MVC app no longer connects directly to SQL. It calls the API using HttpClient and JWT authentication.

## 6. Integration Testing

Show the integration test that calls the API endpoint and verifies HTTP 200 OK and JSON payload.

## 7. Docker

Run:

```powershell
docker compose up --build
```

Show Docker Desktop with all three containers running:

- SQL Server
- API
- MVC frontend

## 8. Conclusion

"This solution demonstrates the progression from enterprise analysis, to monolithic prototype, to service-oriented architecture with automated testing and Docker containerisation."
