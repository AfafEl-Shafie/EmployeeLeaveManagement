# Employee Leave Management API

A secure, testable backend for managing employee leave requests. Employees can submit leave requests, and managers can review, approve, or reject them.

Built with ASP.NET Core Web API, Clean Architecture, Entity Framework Core, and JWT authentication.

## Tech Stack

- C# and ASP.NET Core Web API
- Entity Framework Core with SQL Server
- JWT Bearer Authentication with role-based authorization
- [FluentValidation / manual validation]
- NUnit and [Moq] for unit testing
- Swagger (OpenAPI) for API documentation

## Architecture

The solution follows Clean Architecture, with dependencies pointing inward and no business logic in controllers.

| Project | Responsibility |
|---|---|
| `LeaveManagement.Domain` | Entities (Employee, LeaveRequest), enums, core rules |
| `LeaveManagement.Application` | Services, DTOs, validators, interfaces |
| `LeaveManagement.Infrastructure` | EF Core DbContext, repositories, migrations |
| `LeaveManagementApi` | Controllers, JWT and Swagger configuration |
| `EmployeeLeaveManagement.Tests` | NUnit unit tests |

All services and repositories are registered through dependency injection, and all data access is asynchronous.

## Features

**Authentication**
- Register a new employee or manager
- Login and receive a JWT token containing `UserId`, `Email`, and `Role`

**Leave management**
- Employees create leave requests and view their own
- Managers view all requests (filter by status or employee), then approve or reject them

**Validation rules**
- `EndDate` must be after `StartDate`
- Overlapping leave requests for the same employee are rejected
- Descriptive validation messages are returned

## API Endpoints

| Method | Endpoint | Description | Role |
|---|---|---|---|
| POST | `/api/auth/register` | Register a new employee or manager | Anonymous |
| POST | `/api/auth/login` | Authenticate and return a JWT token | Anonymous |
| POST | `/api/leaves` | Create a new leave request | Employee |
| GET | `/api/leaves/mine` | Get the current user's leave requests | Employee |
| GET | `/api/leaves` | Get all leave requests (filter by `status`, `employeeId`) | Manager |
| PUT | `/api/leaves/{id}/approve` | Approve a leave request | Manager |
| PUT | `/api/leaves/{id}/reject` | Reject a leave request | Manager |

## How to Run the Project

**Prerequisites:** .NET SDK [version, e.g. 8.0], SQL Server (or LocalDB)

1. Clone the repository:
   ```bash
   git clone https://github.com/AfafEl-Shafie/EmployeeLeaveManagement.git
   cd EmployeeLeaveManagement
   ```
2. Update the connection string in `LeaveManagementApi/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.;Database=LeaveManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```
3. Apply the database migrations:
   ```bash
   dotnet ef database update --project LeaveManagement.Infrastructure --startup-project LeaveManagementApi
   ```
4. Run the API:
   ```bash
   dotnet run --project LeaveManagementApi
   ```
5. Open Swagger UI at `https://localhost:[PORT]/swagger`

### Using JWT in Swagger

1. Call `POST /api/auth/login` and copy the returned token.
2. Click **Authorize** in Swagger UI and enter: `Bearer <your-token>`

## Example Credentials (Seeded Users)

| Role | Email | Password |
|---|---|---|
| Manager | [manager@example.com] | [Password123!] |
| Employee | [employee@example.com] | [Password123!] |

## How to Run Tests

```bash
dotnet test
```

The tests cover:
- Leave creation validation
- Leave approval and rejection logic
- Filtering by status and employee
- Authentication service (with mocked dependencies)
- Service and repository layers in isolation
