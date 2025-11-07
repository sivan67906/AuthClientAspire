# Blazor WebAssembly Frontend for AuthService (NET 9)

This client targets your .NET 9 Auth Web API and includes:
- JWT login/refresh/revoke
- Role-aware UI via `AuthorizeView`
- Profile + Addresses CRUD pages

## Configure
Set your API URL in `AuthClient/wwwroot/appsettings.json`:
```json
{ "ApiBaseUrl": "https://localhost:5001" }
```

## Run (from `AuthClient` folder)
```bash
dotnet restore
dotnet run
```

Open: `https://localhost:5173` (or the port shown in console).

## Endpoints expected (from your API)
- POST `/api/auth/register`
- POST `/api/auth/login` -> `{ accessToken, refreshToken, expiresUtc }`
- POST `/api/auth/refresh` -> same shape as login
- POST `/api/auth/revoke` (authorized)
- GET  `/api/users/me` (authorized)
- GET  `/api/users/addresses` (authorized)
- POST `/api/users/addresses` (authorized)
- DELETE `/api/users/addresses/{id}` (authorized)