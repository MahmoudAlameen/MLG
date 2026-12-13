# WebApplication1

An ASP.NET Core MVC application for managing departments and employees with SQL Server persistence.

## Project Structure

```text
Controllers/
  DepartmentController.cs       MVC department actions
  EmployeeController.cs         MVC employee actions
  EmployeeApiController.cs      Employee REST API

Data/
  ApplicationDbContext.cs       Entity Framework Core database context

Dtos/
  EmployeeApiResponse.cs        API response model

Models/
  Department.cs                 Department entity
  Employee.cs                   Employee entity

Repositories/
  Interfaces/                   Repository contracts
  DepartmentRepository.cs       Department data access
  EmployeeRepository.cs         Employee data access

Services/
  Interfaces/                   Service contracts
  DepartmentService.cs          Department business logic
  EmployeeService.cs            Employee business logic

Views/
  Department/                   Department MVC views
  Employee/                     Employee MVC views
  Shared/                       Shared layout and error views

Program.cs                      Application configuration and DI registration
appsettings.json                Application settings and database connection
```

The application follows a small clean architecture:

```text
Controller → Service → Repository → ApplicationDbContext → SQL Server
```

Controllers handle HTTP requests and views. Services contain business logic. Repositories handle database access.

## Requirements

- .NET 10 SDK
- SQL Server or SQL Server Express
- An existing `MLGDB` database with the `Department` and `EMPLOYEE` tables

## Configuration

Update the connection string in `appsettings.json` if required:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=.;Database=MLGDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Ensure SQL Server is running and the configured user can access the database.

## Running the Application

From the project directory, run:

```bash
dotnet restore
dotnet build
dotnet run
```

Alternatively, open the project in Visual Studio and run it using the configured HTTPS profile.

## MVC Routes

- `/` opens the department list.
- `/employees` opens the employee list.
- `/employees/create` creates an employee.
- `/employees/details/{id}` displays employee details.
- `/employees/edit/{id}` edits an employee.
- `/employees/delete/{id}` deletes an employee.

## API Endpoints

- `GET /api/employees` returns all employees.
- `GET /api/employees/developer` returns employees whose name is `developer`, case-insensitively.

## Features

- Create, view, edit, and delete departments.
- Create, view, edit, and delete employees.
- Assign employees to departments.
- Validate department selection when creating or editing employees.
- Prevent deletion of departments that still have employees.
- Provide employee data through REST API endpoints.
- Use Entity Framework Core with SQL Server and dependency injection.
