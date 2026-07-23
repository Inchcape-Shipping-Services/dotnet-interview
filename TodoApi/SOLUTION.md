# TODO API Refactoring Solution

## Overview

The existing TODO API met the functional requirements but had several architectural, security, and maintainability issues that made it unsuitable for production use.

The application was refactored to follow modern ASP.NET Core development practices, improve maintainability, increase testability, and enhance security while preserving the original functionality.

---

# Problems Identified

## Architecture

- Controller instantiated services directly (`new TodoService()`).
- No Dependency Injection.
- Service layer handled database access directly.
- Tight coupling between layers.
- No separation of concerns.

## Security

- SQL Injection vulnerability due to string interpolation in SQL queries.

## Maintainability

- No repository abstraction.
- Hardcoded connection string.
- Duplicate database access logic.
- No logging.
- Limited error handling.

## API Design

- Non-standard REST endpoints.
- Incorrect HTTP status codes.
- Request/response models exposed domain entities.

## Testing

- Existing tests verified very little behavior.
- Tests depended on implementation details.
- Low code coverage.

---

# Improvements Implemented

## Architecture

- Introduced Dependency Injection.
- Added Repository Pattern.
- Introduced interfaces (`ITodoService`, `ITodoRepository`).
- Improved project structure.

## Security

- Replaced dynamic SQL with parameterized queries.
- Removed SQL Injection vulnerabilities.

## Async Programming

- Converted repository and service methods to asynchronous implementations.
- Used async/await throughout the application.

## Logging

- Added structured logging using `ILogger<T>`.

## Exception Handling

- Added Global Exception Middleware.
- Centralized exception handling.

## DTOs

Introduced:

- CreateTodoRequestDto
- UpdateTodoRequestDto
- TodoResponseDto

Domain models are no longer exposed directly.

## Configuration

- Moved database connection string to `appsettings.json`.

## Testing

Added unit tests for:

- Services
- Controllers

Using:

- xUnit
- Moq

---

# Architecture

```
Controller
      │
      ▼
Service
      │
      ▼
Repository
      │
      ▼
SQLite Database
```

Responsibilities:

- Controller → HTTP request handling
- Service → Business logic
- Repository → Data access

---

# How to Run

## Restore Packages

```bash
dotnet restore
```

## Build

```bash
dotnet build
```

## Run API

```bash
dotnet run --project TodoApi
```

## Run Tests

```bash
dotnet test
```

---

# Testing Strategy

The project includes unit tests covering:

- Todo creation
- Todo retrieval
- Todo update
- Todo deletion
- Not Found scenarios
- Repository interaction
- Controller responses

Dependencies are mocked using Moq to isolate business logic.

---

# Design Decisions

The Repository Pattern was introduced to separate business logic from data access and improve testability.

Dependency Injection was used to reduce coupling and align with ASP.NET Core best practices.

DTOs were added to decouple API contracts from persistence models.

Global exception handling centralizes error responses and keeps controllers clean.

Structured logging improves diagnostics and production monitoring.

Parameterized SQL was adopted to eliminate SQL injection risks.