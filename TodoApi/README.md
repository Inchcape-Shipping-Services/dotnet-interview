# TODO API

A simple TODO API built with ASP.NET Core 8.0.

## Getting Started

### Prerequisites
- .NET 8.0 SDK

### Running the Application

1. Navigate to the TodoApi directory:
```
cd TodoApi
```

2. Run the application:
```
dotnet run
```

3. The API will be available at `http://localhost:5164` (or check the console output for the exact URL)

4. Access Swagger UI at `http://localhost:5164/swagger` to test the endpoints

## API Endpoints

Authentication endpoint:

- `POST /api/auth/login` - Get JWT access token

Protected TODO endpoints are under `/api/todos` and require Bearer token:

- `POST /api/todos` - Create a new TODO item
- `GET /api/todos` - Get all TODO items
- `GET /api/todos/{id}` - Get a TODO item by id
- `PUT /api/todos/{id}` - Update a TODO item
- `DELETE /api/todos/{id}` - Delete a TODO item

JWT settings are configured under `Jwt`. Use environment variables or secret stores for production.

## Testing

Run the tests with:
```
cd TodoApi.Tests
dotnet test
```

## Database

The application uses SQLite with Entity Framework Core.

- Connection string is configured under `ConnectionStrings:TodoDb`
- Startup migrations are controlled by `Database:ApplyMigrationsOnStartup`

## Security Notes

- `appsettings.json` does not contain production secrets.
- Use environment variables or secret manager for `Jwt:Issuer`, `Jwt:Audience`, `Jwt:Key`, `Jwt:DemoUsername`, and `Jwt:DemoPassword`.

## Logging

The API uses structured logging with Serilog:

- Console logs for local debugging
- Rolling daily log files under `TodoApi/logs`

## Model Structure

- `Models/Entities` - Persistence entities
- `Models/Requests` - API request DTOs