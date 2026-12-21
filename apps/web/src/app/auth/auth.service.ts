// Ep08 — a small signal-based wrapper around MSAL.
// Components read isSignedIn()/userName(); MSAL does the hard parts
// (redirect, token cache, expiry) so we never handle passwords.
import { Injectable, computed, inject, signal } from '@angular/core';
import { MsalService } from '@azure/msal-angular';
import { authConfig, isAuthConfigured } from './auth.config';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly msal = inject(MsalService);
  private readonly accountName = signal<string | null>(null);
  readonly isConfigured = isAuthConfigured;
  readonly userName = this.accountName.asReadonly();
  readonly isSignedIn = computed(() => this.accountName() !== null);
  readonly message = signal('');

  /** Call once at startup: finish any sign-in redirect, then read cache. */
  init(): void {
    if (!isAuthConfigured) return; // placeholders: stay signed out, browse public
    this.msal.handleRedirectObservable().subscribe({
      next: () => this.refresh(),
      error: () => this.message.set('Sign-in did not complete. Try again.'),
    });
  }

  private refresh(): void {
    const account =
      this.msal.instance.getActiveAccount() ??
      this.msal.instance.getAllAccounts()[0] ??
      null;
    if (account) this.msal.instance.setActiveAccount(account);
    this.accountName.set(account?.name ?? account?.username ?? null);
  }

  signIn(): void {
    if (!isAuthConfigured) {
      this.message.set(
        'Entra ID is not configured yet — add your registration IDs in auth.config.ts (see README).',
      );
      return;
    }
    // Entra's own page checks credentials, never us.
    this.msal.loginRedirect({ scopes: [authConfig.apiScope] });
  }

  signOut(): void {
    this.msal.logoutRedirect({ postLogoutRedirectUri: window.location.origin });
  }
}
