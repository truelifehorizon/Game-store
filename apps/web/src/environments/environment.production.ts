// Ep11 — production addresses. Replace the API host with your App
// Service name from docs/DEPLOY_AZURE.md, then rebuild. The Entra
// IDs in auth.config.ts must also be real before sign-in works live.
export const environment = {
  production: true,
  apiBaseUrl: 'https://REPLACE_WITH_API_APP_NAME.azurewebsites.net/api',
};
