# API Documentation — CustomerSupport.API

Base URL (dev): `https://localhost:5001`
All requests/responses are `application/json`. Protected endpoints require a
Bearer token: `Authorization: Bearer <JWT>`.

A Postman collection equivalent of this document can be exported from
Swagger UI at `/swagger/v1/swagger.json`.

---

## 1. Auth

### POST `/api/auth/register`
Create a new customer account.

Request:
```json
{
  "name": "Aniket Singh",
  "email": "aniket@example.com",
  "password": "P@ssw0rd!"
}
```

Responses:
- `200 OK` — `{ "message": "Registered successfully" }`
- `400 Bad Request` — validation errors or email already used.

### POST `/api/auth/login`
Authenticate and receive a JWT.

Request:
```json
{ "email": "aniket@example.com", "password": "P@ssw0rd!" }
```

Response `200 OK`:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAt": "2026-06-03T12:00:00Z",
  "role": "Customer"
}
```

- `401 Unauthorized` — invalid credentials.

---

## 2. Tickets  (Bearer required)

### GET `/api/tickets`
Returns tickets for the authenticated user. Admins receive all tickets.

Response `200 OK`:
```json
[
  {
    "ticketId": 1,
    "title": "Cannot login to portal",
    "description": "Receiving 401...",
    "status": "Open",
    "createdDate": "2026-06-03T05:14:21Z",
    "updatedDate": null,
    "customerId": 2
  }
]
```

### GET `/api/tickets/{id}`
- `200 OK` — Ticket DTO
- `404 Not Found` — id does not exist
- `403 Forbidden` — customer requesting another customer's ticket

### POST `/api/tickets`
Create a new ticket for the authenticated customer.

Request:
```json
{
  "title": "Invoice download fails",
  "description": "PDF download throws an error on billing page."
}
```
- `201 Created` — returns the created Ticket DTO with `Location` header.
- `400 Bad Request` — validation failure.

### PUT `/api/tickets/{id}`
Update title/description/status. Status changes restricted to `Admin`.

Request:
```json
{ "title": "Updated", "description": "Updated", "status": "InProgress" }
```

- `204 No Content` — success
- `403 Forbidden` — non-admin trying to change status
- `404 Not Found`

### DELETE `/api/tickets/{id}`  (Admin only)
- `204 No Content`
- `403 Forbidden`
- `404 Not Found`

---

## 3. Conceptual — AI Agent (MCP) Endpoint

### POST `/api/ai/summarize`
Returns a one-paragraph summary + suggested response template for a ticket.
*Not implemented in the current submission; defined here for future
microservice extraction.*

Request:
```json
{ "ticketId": 2 }
```
Response:
```json
{
  "summary": "Customer reports PDF generation failure on billing page...",
  "suggestedReply": "Hi, thanks for reporting. We are investigating..."
}
```

---

## 4. Error Format (ProblemDetails)

```json
{
  "type": "https://httpstatuses.com/400",
  "title": "ValidationError",
  "status": 400,
  "errors": { "Email": ["Email is required."] },
  "traceId": "00-abc123..."
}
```

---

## 5. Status Codes Summary

| Code | Meaning                              |
| ---- | ------------------------------------ |
| 200  | OK                                   |
| 201  | Created                              |
| 204  | No content                           |
| 400  | Validation / bad request             |
| 401  | Missing or invalid JWT               |
| 403  | Authenticated but not authorized     |
| 404  | Resource not found                   |
| 500  | Unhandled server error               |
