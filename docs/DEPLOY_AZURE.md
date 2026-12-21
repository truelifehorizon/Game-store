# Deploy to Azure (Ep11) — config & runbook

> Nothing in this repo creates Azure resources for you. Follow these
> steps in your own subscription when you are ready. **Cost caution:**
> Azure SQL + App Service bill while they exist, even idle. Pick the
> smallest tiers, set a budget alert first, and delete the resource
> group when you finish experimenting.

## The three boxes in the cloud

| Box | Azure service | What goes there |
|---|---|---|
| Browser | Static Web Apps | Angular build (`apps/web/dist/web/browser`) |
| API | App Service (Linux, .NET 11) | `apps/api` publish output |
| Database | Azure SQL Database | EF Core migrations + seed |

## 1. Resource group + budget alert

One resource group (e.g. `rg-game-store`) in one region holds
everything, so cleanup is one delete. Add a cost budget alert
(e.g. $20) before creating anything billable.

## 2. Azure SQL

- Create a SQL server + database (smallest tier that fits learning).
- Firewall: allow Azure services + your IP for migrations.
- Connection string goes in App Service **app settings** as
  `ConnectionStrings__DefaultConnection` — never in Git.

## 3. App Service (API)

- Linux, .NET 11 runtime, HTTPS only.
- App settings: `ConnectionStrings__DefaultConnection`,
  `AzureAd__TenantId`, `AzureAd__ClientId`, `AzureAd__Audience`,
  `Cors__AllowedOrigins__0` = your Static Web Apps URL.
- Deploy: `dotnet publish apps/api -c Release`, then zip deploy
  (Ep12 automates this with OIDC).

## 4. Migrations, safely

Prefer a migration bundle over running EF from your laptop:

```bash
dotnet ef migrations bundle --project apps/api -o efbundle
./efbundle --connection "<azure-sql-connection-string>"
```

Back up / snapshot before schema changes in production. Seed data
arrives with the first migration (six games).

## 5. Static Web Apps (web)

- Build with production config so `environment.production.ts` is used:
  set the real API host there first, then `npx ng build`.
- `apps/web/public/staticwebapp.config.json` ships with the build and
  handles SPA fallback routing.
- Add the Static Web Apps URL as an Entra SPA redirect URI, and as
  the API's CORS origin (step 3).

## 6. Smoke test

1. `GET https://<api>.azurewebsites.net/health` → `{"status":"ok",...}`
2. `GET /api/games` → six seeded games.
3. Open the site: games load, sign-in redirects to Entra and back,
   a write (add game / checkout) succeeds signed-in, 401 signed-out.
4. Check App Service log stream if anything 500s — read the first
   error, fix one thing, redeploy.

## Secrets checklist

- No connection strings, client secrets, or tokens in Git — ever.
- App settings / Key Vault hold secrets; IDs (tenant/client) are
  name tags and may live in config.
- Rotate anything that was ever pasted into a chat, issue, or commit.
