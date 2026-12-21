# Build with AI: Full-Stack Game Store

Build a real full-stack app with AI as your pair programmer — and stay in charge of every decision.

**Watch the series:** [Build with AI playlist on Zero to AI Builder](https://www.youtube.com/playlist?list=PLaz6Uy8nqga4)

In 12 short episodes we build a game store from an empty repo to a launched app:
Browser → API → Database → Cloud.

- **Front end:** Angular (Standalone, Zoneless, Signals, `httpResource`, Signal Forms) in `apps/web`
- **Back end:** .NET Web API with EF Core in `apps/api`
- **Data:** SQL Server / Azure SQL
- **Sign-in:** Microsoft Entra ID (public reads, protected writes)
- **Ship it:** GitHub Actions CI/CD to Azure

Made for novice programmers, career switchers, and self-taught developers. No jargon without a definition.

## Run it (final — all 12 episodes)

Prerequisites: Node LTS + Angular CLI, .NET SDK, Git (Ep02 verifies each).

```bash
# One-time: create the database + seed six games (Ep04)
cd apps/api
dotnet tool install --global dotnet-ef   # if needed
dotnet ef database update
cd ../..

# Terminal 1 — the API (try /health, /api/games, /api/games/1)
cd apps/api
dotnet run

# Terminal 2 — the storefront (http://localhost:4200)
cd apps/web
npm install
npm start
```

## Branch guide

Each milestone branch is the finished code at that point in the series:

| Branch | Episode |
|---|---|
| `ep-03-start` | Ep03 Scaffolding — this scaffold |
| `ep-04-end` | Ep04 Database First ✅ |
| `ep-05-end` | Ep05 Build the API ✅ |
| `ep-06-end` | Ep06 Angular Signals UI ✅ |
| `ep-07-end` | Ep07 Forms & Full CRUD ✅ |
| `ep-08-end` | Ep08 Sign In with Entra ID ✅ |
| `ep-09-end` | Ep09 Cart & Checkout Flow ✅ |
| `ep-10-end` | Ep10 Tests & CI ✅ |
| `ep-11-end` | Ep11 Deploy to Azure ✅ |
| `ep-12-end` | Ep12 CI/CD & Launch ✅ |
| `main` | Final version (= `ep-12-end`) |

## Episodes

1. How Web Apps Work · 2. Setup · 3. Scaffolding · 4. Database First ·
5. Build the API · 6. Angular Signals UI · 7. Forms & Full CRUD ·
8. Sign In with Entra ID · 9. Cart & Checkout Flow · 10. Tests & CI ·
11. Deploy to Azure · 12. CI/CD & Launch

## CI/CD & launch (Ep12)

`docs/workflows/deploy.yml` deploys API + web to Azure with OIDC
(no stored Azure secret), manual trigger + production approval gate.
[`docs/LAUNCH_CHECKLIST.md`](docs/LAUNCH_CHECKLIST.md) is the honest
pre-flight list: Entra IDs, Azure resources, workflow activation,
smoke test, rollback, and this build's deliberate limitations
(mock checkout, no payments).

## Deploy to Azure (Ep11)

Config + runbook only — no resources are created for you. See
[`docs/DEPLOY_AZURE.md`](docs/DEPLOY_AZURE.md): Azure SQL, App Service,
Static Web Apps, secrets in app settings, cost caution, smoke test.
The web app reads its API address from
`apps/web/src/environments/` (localhost in dev, Azure in production).

> **Workflow files note:** the GitHub App used to build this repo
> cannot write `.github/workflows/` (403). The ready-to-use workflows
> live in [`docs/workflows/`](docs/workflows/); move them into
> `.github/workflows/` in the GitHub UI (or grant the App the
> *Workflows* permission) to activate CI/CD.

## Tests & CI (Ep10)

```bash
dotnet test apps/api.Tests        # API unit tests (fake repo + in-memory EF)
cd apps/web && npx ng test --watch=false   # cart + app tests (Vitest)
```

`.github/workflows/ci.yml` runs both builds and both test suites on
every push to `main`/`ep-*` and every pull request.

## Cart & mock checkout (Ep09)

Cart state lives in one Signals store (`cart/cart.service.ts`):
computed count/total, persisted in `localStorage`. Checkout posts
game IDs + quantities to protected `POST /api/orders`; the API
recalculates every price from the database, snapshots unit prices,
and deduplicates retries via an idempotency key. **Mock checkout
only — no card details, no real payments.** Apply the new migration
with `dotnet ef database update`.

## Entra ID setup (Ep08)

Public reads, protected writes. Until you add real IDs, browsing works
and writes return 401 (fail closed).

1. In Microsoft Entra ID, register the **API**: expose a scope named
   `access_as_user` (Application ID URI `api://<api-client-id>`).
2. Register the **SPA**: platform *Single-page application*, redirect URI
   `http://localhost:4200`; add API permission for `access_as_user`.
3. API: put tenant/API client IDs in `apps/api/appsettings.json` (`AzureAd`).
4. Web: put SPA client ID, tenant ID, and scope in
   `apps/web/src/app/auth/auth.config.ts`.
5. IDs are name tags, not secrets. Never commit a client secret, and
   never put one in browser code.

See `ARCHITECTURE.md` for the four-box map and sequence diagrams.
