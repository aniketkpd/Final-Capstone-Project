# Final Demo — End-to-End Walkthrough

Target duration: **6–8 minutes**. Audience: client SME panel.

## 0. Pre-Demo Checklist (run 5 minutes before)

- [ ] `docker compose up -d sqlserver` is healthy.
- [ ] `dotnet ef database update` applied (or `01_schema.sql` + `02_seed.sql` executed).
- [ ] `dotnet run --project CustomerSupport.API` reachable at `https://localhost:5001/swagger`.
- [ ] `dotnet run --project CustomerSupport.MVC` reachable at `https://localhost:5002`.
- [ ] Seed admin login: `admin@support.local` / `Admin@123`.
- [ ] Seed customer login: `aniket@example.com` / `P@ssw0rd!`.

## 1. Script

### Step 1 — Problem framing (45 sec)
"Our client needs a scalable customer engagement platform to capture and resolve
service tickets, with secure REST APIs ready for future microservices and an
AI-assisted resolution path."

### Step 2 — Architecture (60 sec)
Open `Documentation/Architecture.md`, walk through the high-level diagram:
Browser → MVC → API → EF Core → SQL Server, plus the conceptual AI/MCP agent
and the Azure deployment topology.

### Step 3 — Customer flow (90 sec)
1. Navigate to `/Account/Login`, log in as **Aniket**.
2. Go to `/Tickets`, click **Create**, file a ticket:
   *Title:* "Invoice PDF blank", *Description:* "Page renders empty since 2 June".
3. Submit → ticket appears in the list (AJAX refresh, no full reload).
4. Open the ticket details page; show status badge = **Open**.

### Step 4 — Admin flow (75 sec)
1. Logout, log in as **admin@support.local**.
2. Open `/Admin` — table shows all customers' tickets.
3. Change status of the new ticket from **Open** → **InProgress**.
4. Highlight that `UpdatedDate` populated automatically (SQL trigger).

### Step 5 — API & Security (75 sec)
1. Open Swagger UI `/swagger`.
2. Hit `POST /api/auth/login` to obtain a JWT.
3. Authorize Swagger with the token.
4. Call `GET /api/tickets` — show admin sees all rows.
5. Remove token, retry → `401 Unauthorized`.

### Step 6 — Database peek (45 sec)
SSMS / Azure Data Studio:
```sql
SELECT TOP 5 * FROM dbo.Tickets ORDER BY CreatedDate DESC;
SELECT CASE Status WHEN 0 THEN 'Open' WHEN 1 THEN 'InProgress' ELSE 'Closed' END,
       COUNT(*) FROM dbo.Tickets GROUP BY Status;
```

### Step 7 — DevOps & AI (45 sec)
- Show `.github/workflows/ci.yml` (build → test → docker push).
- Show `Dockerfile` and explain Azure App Service deployment.
- Open `DevOps_AI_Assets/copilot_prompts.txt` — narrate two example prompts
  used during development.

### Step 8 — Q&A prep (closing)
Be ready for:
- "How would you scale this to 1M tickets?" — discuss read replicas, CQRS,
  output caching, and pulling the AI agent into a separate microservice.
- "How is the JWT secret rotated?" — Azure Key Vault reference in
  `appsettings.Production.json`.
- "Where does the AI agent live?" — conceptual `/api/ai/summarize` endpoint,
  designed as a future MCP-compatible service.


