# System Architecture — Customer Engagement & Service Analytics

## 1. Overview

A layered ASP.NET Core solution exposing a secure REST API and a server-rendered
MVC portal for the **Customer Engagement Platform**. The system manages
**Customers** and **Tickets**, supports JWT-based authentication with role-based
authorization (`Customer`, `Admin`), and is designed for containerized deployment
to Azure App Service with a CI/CD pipeline via GitHub Actions.

## 2. High-Level Architecture Diagram

```text
                ┌─────────────────────────────────────────────┐
                │                Browser / Client             │
                │  (Razor Pages UI + AJAX, Postman, Swagger)  │
                └───────────────┬─────────────────────────────┘
                                │ HTTPS
              ┌─────────────────┴──────────────────┐
              │                                    │
              ▼                                    ▼
   ┌──────────────────────┐            ┌────────────────────────┐
   │ CustomerSupport.MVC  │  AJAX /    │  CustomerSupport.API   │
   │ (ASP.NET Core MVC,   │  HttpClient│  (ASP.NET Core Web API)│
   │  Razor, TagHelpers)  ├───────────►│  Controllers + DTOs    │
   └──────────┬───────────┘            │  JWT Auth Middleware   │
              │                        │  FluentValidation      │
              │                        └──────────┬─────────────┘
              │                                   │
              │                                   ▼
              │                        ┌────────────────────────┐
              │                        │   Service Layer        │
              │                        │  (Business Rules,      │
              │                        │   JwtService, etc.)    │
              │                        └──────────┬─────────────┘
              │                                   │
              │                                   ▼
              │                        ┌────────────────────────┐
              │                        │   Data Access (EF Core │
              │                        │   AppDbContext + Repo) │
              │                        └──────────┬─────────────┘
              │                                   │
              │                                   ▼
              │                        ┌────────────────────────┐
              └───────────────────────►│   MS SQL Server        │
                                       │   (Customers, Tickets) │
                                       └────────────────────────┘

                ┌─────────────────────────────────────────────┐
                │   Conceptual: AI Agent (MCP) endpoint for   │
                │   ticket summarization / suggested replies  │
                └─────────────────────────────────────────────┘
```

## 3. Layered Project Structure

```text
CustomerSupport.sln
├── CustomerSupport.API/        # REST API, JWT, Swagger
│   ├── Controllers/            # Auth, Tickets
│   ├── Services/               # JwtService, business services
│   ├── Models/                 # Customer, Ticket
│   ├── Dtos/                   # Request/Response contracts
│   ├── Data/                   # AppDbContext, Migrations
│   └── Program.cs
├── CustomerSupport.MVC/        # Razor + AJAX portal
│   ├── Controllers/            # Account, Tickets, Admin, Home
│   ├── Views/                  # _Layout, Login, Register, Tickets, Admin
│   └── Models/                 # ViewModels
└── CustomerSupport.Tests/      # xUnit / TDD
```

## 4. Data Model (ER)

```text
┌─────────────────────────┐              ┌──────────────────────────┐
│        Customer         │ 1          * │          Ticket          │
├─────────────────────────┤◄────────────►├──────────────────────────┤
│ PK CustomerId  INT      │   CustomerId │ PK TicketId   INT        │
│    Name        NVARCHAR │              │    Title       NVARCHAR  │
│    Email       NVARCHAR │              │    Description NVARCHAR  │
│    PasswordHash         │              │    Status      INT enum  │
│    Role  (Customer|Admin)│             │    CreatedDate DATETIME2 │
└─────────────────────────┘              │    UpdatedDate DATETIME2 │
                                         │ FK CustomerId            │
                                         └──────────────────────────┘
```

Status enum → `0 = Open`, `1 = InProgress`, `2 = Closed`.

## 5. Security

- ASP.NET Core Identity-style password hashing (BCrypt).
- JWT bearer tokens signed with HMAC-SHA256; 60-minute expiry.
- `[Authorize(Roles = "Admin")]` on administrative endpoints.
- Server-side model validation + FluentValidation on DTOs.
- HTTPS enforced; CORS restricted to MVC origin in production.

## 6. Deployment Topology (Conceptual)

```text
GitHub Repo ──► GitHub Actions (build → test → docker push)
                                     │
                                     ▼
                         Azure Container Registry
                                     │
                                     ▼
           ┌────────────────────────────────────────────┐
           │ Azure App Service (Linux container)        │
           │   ├─ CustomerSupport.API   (port 8080)     │
           │   └─ CustomerSupport.MVC   (port 8081)     │
           └────────────────────────────────────────────┘
                                     │
                                     ▼
                           Azure SQL Database
```

## 7. Cross-Cutting Concerns

| Concern        | Implementation                                |
| -------------- | --------------------------------------------- |
| Logging        | Serilog → Console + rolling file              |
| Exceptions     | Global middleware → ProblemDetails JSON       |
| Validation     | DataAnnotations + FluentValidation            |
| Testing        | xUnit + Moq (TDD, repository & service layer) |
| Documentation  | Swashbuckle (Swagger UI at `/swagger`)        |
