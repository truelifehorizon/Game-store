// Ep11 — environment config: the same code, different addresses.
// Development points at your laptop; production (environment.production.ts,
// swapped in by angular.json fileReplacements) points at Azure.
// No secrets here — anything in browser code is public by definition.
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5000/api',
};
