# Architecture — the four boxes

Every web app is four boxes. This store is no different.

| Box | Here | Job |
|---|---|---|
| Browser | Angular app (`apps/web`) | Draws the storefront, holds UI state in signals |
| API | .NET Web API (`apps/api`) | The waiter: takes requests, enforces rules |
| Database | SQL Server / Azure SQL via EF Core | The memory: games, orders |
| Cloud | Azure (Static Web Apps, App Service, Azure SQL) | Where it all lives for real users |

## A click, end to end (Ep01/Ep06)

```mermaid
sequenceDiagram
    participant U as User
    participant B as Browser (Angular)
    participant A as API (.NET)
    participant D as Database (SQL)
    U->>B: Opens the store
    B->>A: GET /api/games
    A->>D: SELECT games
    D-->>A: Rows
    A-->>B: JSON DTOs
    B-->>U: Game cards drawn
```

## Scaffold health check (Ep03)

```mermaid
sequenceDiagram
    participant B as Browser
    participant A as API (.NET)
    B->>A: GET /health
    A-->>B: { status: "ok" }
```

## Sign-in (Ep08)

```mermaid
sequenceDiagram
    participant B as Browser (MSAL)
    participant E as Microsoft Entra ID
    participant A as API (.NET)
    B->>E: Sign in
    E-->>B: Access token (JWT)
    B->>A: POST /api/games + token
    A->>A: Validate token, [Authorize]
    A-->>B: 201 Created (or 401/403)
```

## Deploy (Ep11/Ep12)

```mermaid
sequenceDiagram
    participant G as GitHub Actions
    participant Az as Azure (OIDC login)
    participant W as Static Web Apps
    participant A as App Service
    G->>Az: OIDC token (no stored password)
    G->>W: Deploy Angular build
    G->>A: Deploy .NET API
```
