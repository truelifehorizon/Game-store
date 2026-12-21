// Ep08 — MSAL configuration: names, not secrets.
// Register TWO apps in Entra ID (see README): this SPA and the API.
// IDs below are public name tags. A client secret must NEVER appear
// in browser code — if a tutorial asks for one, close the tab.
import { InteractionType, PublicClientApplication } from '@azure/msal-browser';
import type { IPublicClientApplication } from '@azure/msal-browser';
import type { MsalInterceptorConfiguration } from '@azure/msal-angular';
import { environment } from '../../environments/environment';

export const authConfig = {
  // Replace with your SPA registration's Application (client) ID.
  clientId: 'REPLACE_WITH_SPA_CLIENT_ID',
  // Replace with your tenant ID (or 'common' for any Microsoft account).
  tenantId: 'REPLACE_WITH_TENANT_ID',
  // The API's exposed scope: api://<api-client-id>/access_as_user
  apiScope: 'api://REPLACE_WITH_API_CLIENT_ID/access_as_user',
  apiBaseUrl: environment.apiBaseUrl, // Ep11: follows the environment
};

// True only after real registration IDs replace the placeholders.
export const isAuthConfigured = !authConfig.clientId.startsWith('REPLACE_');

export function msalInstanceFactory(): IPublicClientApplication {
  return new PublicClientApplication({
    auth: {
      clientId: authConfig.clientId,
      authority: `https://login.microsoftonline.com/${authConfig.tenantId}`,
      redirectUri: window.location.origin,
    },
    cache: { cacheLocation: 'localStorage' },
  });
}

// The interceptor attaches a Bearer token to API *writes* only.
// Public GETs stay token-free, so browsing never triggers sign-in.
export const msalInterceptorConfig: MsalInterceptorConfiguration = {
  interactionType: InteractionType.Redirect,
  protectedResourceMap: new Map([
    [
      authConfig.apiBaseUrl,
      ['POST', 'PUT', 'DELETE'].map((httpMethod) => ({
        httpMethod,
        scopes: [authConfig.apiScope],
      })),
    ],
  ]),
};
