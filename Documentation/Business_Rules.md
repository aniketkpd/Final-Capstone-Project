# Core Business Rules

Scope: Customer Engagement & Service Analytics platform.
These rules are enforced by the API service layer and validated by unit tests.

## 1. Accounts

- BR-1.1 Email must be unique across all customers (DB unique index + service check).
- BR-1.2 Password must be at least 8 chars, contain 1 upper, 1 lower, 1 digit,
  and 1 special character. Stored only as a BCrypt hash.
- BR-1.3 Default role on registration is `Customer`. The `Admin` role can only
  be assigned via a seed script or by another admin.
- BR-1.4 A customer cannot be deleted while open tickets exist; tickets cascade
  on hard delete (admin operation only).

## 2. Tickets

- BR-2.1 Title is required, max 150 chars; Description required, max 2000.
- BR-2.2 New ticket status is always `Open`.
- BR-2.3 Valid status transitions:
  `Open → InProgress`, `InProgress → Closed`, `Open → Closed`.
  Reopening a `Closed` ticket is **not** allowed; customer must create a new one.
- BR-2.4 A customer may only view, edit (title/description), or delete their own
  tickets. Status changes are restricted to `Admin`.
- BR-2.5 `UpdatedDate` is set automatically by the SQL trigger
  `trg_Tickets_UpdatedDate` on every UPDATE.
- BR-2.6 Closing a ticket records the closing timestamp in `UpdatedDate` and
  freezes Title/Description from further edits.

## 3. Analytics & SLA (Conceptual)

- BR-3.1 SLA target: every new ticket must reach `InProgress` within 24 hours.
- BR-3.2 Daily report aggregates tickets per status, per customer and per agent.
- BR-3.3 Backlog = count of tickets in `Open` or `InProgress` older than 48h.

## 4. Security

- BR-4.1 All `/api/tickets/*` endpoints require a valid JWT.
- BR-4.2 Role claim is read from the token; never trusted from request body.
- BR-4.3 Failed login attempts are logged; 5 failures within 10 minutes lock
  the account for 15 minutes (rate-limit middleware).
- BR-4.4 All write operations are logged with `UserId`, `Action`, `EntityId`,
  `Timestamp` to the rolling log file.

## 5. AI / MCP Agent (Conceptual)

- BR-5.1 AI summarization is opt-in per ticket and never stores PII outside the
  database.
- BR-5.2 The agent must include a disclosure footer on suggested replies before
  they are sent to customers.
