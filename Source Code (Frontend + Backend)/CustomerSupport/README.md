# Customer Support Ticket Management System

Capstone project — **ASP.NET Core MVC + Web API + EF Core + SQL Server + JWT**.

One solution, two projects (no extra class libraries):
- `CustomerSupport.API` — Web API (JWT auth, EF Core, SQL Server)
- `CustomerSupport.MVC` — MVC frontend that consumes the API

## Features

**Customer**: register, login, create ticket, view own tickets, see status.
**Admin**: login, view all tickets, change status (Open / InProgress / Closed).

## Run locally

Prerequisites: .NET 8 SDK + SQL Server (LocalDB on Windows works out of the box).

```bash
# 1. Restore
dotnet restore

# 2. Run API (terminal 1)
dotnet run --project CustomerSupport.API
# API: http://localhost:5080  (Swagger at /swagger)

# 3. Run MVC (terminal 2)
dotnet run --project CustomerSupport.MVC
# MVC: http://localhost:5081
```

The database is created automatically on first run via `EnsureCreated()`,
and a seeded admin user is inserted:

- **Admin**: `admin@support.com` / `Admin@123`

## Demo flow (the 6 things)

1. Register as a customer → auto-logged in.
2. Create a ticket → appears on "My Tickets" with status **Open**.
3. Logout, login as admin (`admin@support.com` / `Admin@123`).
4. Admin sees the ticket on "All Tickets".
5. Admin changes status to **In Progress** or **Closed**.
6. Logout, login as customer → updated status is visible.

## Run with Docker

```bash
docker compose up --build
# MVC: http://localhost:5081
# API: http://localhost:5080
```

## Tech

- ASP.NET Core 8.0 MVC + Web API
- Entity Framework Core 8 (Code-First, SQL Server)
- JWT Bearer authentication
- Role-based authorization (`Customer`, `Admin`)
- BCrypt password hashing
- Swagger / OpenAPI
- Bootstrap-free hand-styled CSS

## API endpoints

| Method | Endpoint | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | – | Register customer |
| POST | `/api/auth/login` | – | Login, returns JWT |
| GET  | `/api/tickets` | Any | Customer: own tickets. Admin: all. |
| GET  | `/api/tickets/{id}` | Any | Get single (own or admin) |
| POST | `/api/tickets` | Any | Create ticket |
| PUT  | `/api/tickets/{id}/status` | Admin | Update status |
| DELETE | `/api/tickets/{id}` | Admin | Delete |

## Project layout

```
CustomerSupport.sln
├─ CustomerSupport.API/
│  ├─ Controllers/   (Auth, Tickets)
│  ├─ Data/          (AppDbContext)
│  ├─ Models/        (Customer, Ticket)
│  ├─ Dtos/
│  ├─ Services/      (JwtService)
│  └─ Program.cs
└─ CustomerSupport.MVC/
   ├─ Controllers/   (Home, Account, Tickets, Admin)
   ├─ Models/        (ViewModels)
   ├─ Services/      (ApiClient)
   ├─ Views/
   └─ Program.cs
```

## Azure hosting (conceptual)

- Deploy `CustomerSupport.API` to an **Azure App Service** (Linux, .NET 8).
- Deploy `CustomerSupport.MVC` to a second App Service; configure
  `ApiBaseUrl` in App Settings to point to the API's URL.
- Use **Azure SQL Database**; set `ConnectionStrings__DefaultConnection`
  in API App Settings.
- Set JWT secret via App Settings (`Jwt__Key`).
- Optional: containerize using included Dockerfiles and push to
  **Azure Container Registry**, deploy via Azure Container Apps.
