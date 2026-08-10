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

All endpoints are under `/api` and require authentication (JWT):

- `POST /api/todo` - Create a new TODO item
- `GET /api/todo` - Get all TODO items
- `GET /api/todo/{id}` - Get TODO item by id
- `PUT /api/todo/{id}` - Update a TODO item
- `DELETE /api/todo/{id}` - Delete a TODO item

Authentication

The API uses JWT Bearer tokens. A simple demo login endpoint is available to obtain a token:

Example (demo credentials) — call the login endpoint to receive a token:

```
curl -X POST http://localhost:5164/api/authentication/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"password"}'
```

The response will be JSON with a token, e.g.:

```
{ "token": "eyJhbGciOiJI..." }
```

Use the token in the Authorization header for subsequent requests:

```
curl -H "Authorization: Bearer <token>" http://localhost:5164/api/todo
```

You can also use Swagger UI: click Authorize and paste `Bearer <token>` to authenticate requests from the UI.

## Testing

Run the tests with:
```
cd TodoApi.Tests
dotnet test
```

## Database

The application uses SQLite with a file-based database (`todos.db`) that is automatically created on startup.

## Key Vault & production secrets

In Development the app reads secret values directly from appsettings.json. In non-development environments the app can load secrets from Azure Key Vault and override configuration values.

How to name secrets in Key Vault
- Use double-dash ("--") to map secret names to configuration sections and keys used by IConfiguration. Examples:
  - Jwt--Key                   -> configuration key Jwt:Key
  - ConnectionStrings--Default -> configuration key ConnectionStrings:Default
  - Redis--ConnectionString    -> configuration key Redis:ConnectionString
  - CacheSettings--TodoCacheDurationSeconds -> configuration key CacheSettings:TodoCacheDurationSeconds

How to enable Key Vault at runtime
- Provide the Key Vault endpoint via an environment variable or configuration: KEYVAULT_ENDPOINT (e.g. https://my-vault.vault.azure.net/) or appsettings KeyVault:Endpoint.
- The app uses DefaultAzureCredential, which supports multiple auth flows:
  - Managed Identity (recommended for production on Azure)
  - Service principal via environment variables: AZURE_CLIENT_ID, AZURE_TENANT_ID, AZURE_CLIENT_SECRET
  - Developer auth (Visual Studio / Azure CLI) when running locally

Example (PowerShell) to set the vault endpoint for the process:

```
$env:KEYVAULT_ENDPOINT = 'https://my-vault.vault.azure.net/'
```

Example (PowerShell) to set service principal credentials:

```
$env:AZURE_CLIENT_ID = '<client-id>'
$env:AZURE_TENANT_ID = '<tenant-id>'
$env:AZURE_CLIENT_SECRET = '<client-secret>'
```

Notes
- Store only non-development secrets in Key Vault (do not keep production keys in appsettings.json).
- Ensure the identity used by DefaultAzureCredential has Get/List access to secrets in the Key Vault.
- When deploying, prefer Managed Identity + Key Vault to avoid storing credentials on the host.