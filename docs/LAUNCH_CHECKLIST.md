# Launch checklist (Ep12)

## Before first deploy
- [ ] Entra ID: API + SPA registrations created; real tenant/client
      IDs in `apps/api/appsettings.json` / Azure app settings and
      `apps/web/src/app/auth/auth.config.ts`; SPA redirect URIs include
      localhost:4200 and the Static Web Apps URL.
- [ ] Azure: resource group, Azure SQL, App Service, Static Web Apps
      created per `docs/DEPLOY_AZURE.md`; budget alert set.
- [ ] App settings set (connection string, AzureAd__*, Cors__AllowedOrigins__0).
- [ ] `environment.production.ts` points at the real API host.
- [ ] Migrations applied (bundle); six seed games visible via /api/games.
- [ ] Workflows activated: move `docs/workflows/ci.yml` and
      `docs/workflows/deploy.yml` into `.github/workflows/`
      (the build App could not write workflow files — 403).
- [ ] CI green on main: API build + tests, web build + tests.
      This is also the first real `dotnet build` of the API.
- [ ] OIDC: federated credential for this repo; GitHub variables
      AZURE_CLIENT_ID / AZURE_TENANT_ID / AZURE_SUBSCRIPTION_ID /
      API_APP_NAME set; `production` environment requires reviewers.

## Deploy
- [ ] Run the Deploy workflow manually, type `deploy`, approve the
      production environment gate.
- [ ] Smoke test: /health ok, /api/games returns games, site loads,
      sign-in works, signed-out write = 401, mock checkout confirms.

## After launch
- [ ] Tag the launch: `git tag v1.0` on the ep-12-end commit.
- [ ] Watch App Service logs + Azure cost for the first days.
- [ ] Rollback plan: redeploy the previous publish artifact / revert
      the merge commit; database changes roll forward with a new
      migration, never by editing an applied one.
- [ ] Add the live site + repo links to the YouTube descriptions.

## Honest limitations of this teaching build
- Mock checkout only: no payments. A real store integrates a payment
  provider and confirms orders via webhook.
- No rate limiting, pagination, or image uploads — good next-season
  episodes, deliberate omissions here.
