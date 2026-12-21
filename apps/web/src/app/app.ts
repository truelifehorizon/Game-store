// Ep06 Signals UI + Ep07 Forms & Full CRUD.
// One Signal Form adds and edits; the model is a signal, rules wrap it,
// and form state (valid/touched/errors) is just more signals.
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { HttpClient, httpResource } from '@angular/common/http';
import { CurrencyPipe } from '@angular/common';
import { form, FormField, min, required } from '@angular/forms/signals';
import { GameCard } from './game-card/game-card';
import { AuthService } from './auth/auth.service';
import { CartService } from './cart/cart.service';
import type { Game } from './models/game';
import { environment } from '../environments/environment';

// Ep11: one configured base URL; dev = localhost, prod = Azure.
const API = `${environment.apiBaseUrl}/games`;
const ORDERS_API = `${environment.apiBaseUrl}/orders`;

// Ep09 confirmation receipt, exactly as the API returns it.
interface OrderConfirmation {
  id: number; status: string; total: number; placedAt: string;
  items: { gameId: number; title: string; unitPrice: number; quantity: number }[];
}

// The form model: what the user is typing, before it becomes a Game.
interface GameForm {
  title: string;
  genre: string;
  price: number;
  releaseDate: string;
  imageUrl: string;
}
const emptyForm: GameForm = { title: '', genre: '', price: 0, releaseDate: '', imageUrl: '' };

@Component({
  selector: 'app-root',
  imports: [GameCard, FormField, CurrencyPipe],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  private readonly http = inject(HttpClient);
  // Ep08: sign-in state drives which buttons exist (kindness);
  // the API's [Authorize] is the real guard (truth).
  protected readonly auth = inject(AuthService);
  protected readonly cart = inject(CartService);
  protected readonly confirmation = signal<OrderConfirmation | null>(null);
  protected readonly checkoutError = signal('');
  protected readonly placingOrder = signal(false);
  // One key per checkout attempt: retries reuse it, so a double-click
  // cannot create two orders (idempotency).
  private checkoutKey = crypto.randomUUID();
  protected readonly title = signal('Game Store');

  protected readonly games = httpResource<Game[]>(() => API);
  protected readonly search = signal('');
  protected readonly genre = signal('All');
  protected readonly genres = computed(() => [
    'All',
    ...new Set((this.games.value() ?? []).map((g) => g.genre)),
  ]);
  protected readonly filtered = computed(() =>
    (this.games.value() ?? []).filter(
      (g) =>
        g.title.toLowerCase().includes(this.search().toLowerCase()) &&
        (this.genre() === 'All' || g.genre === this.genre()),
    ),
  );

  // Ep07: null = adding a new game; a number = editing that id.
  protected readonly editingId = signal<number | null>(null);
  protected readonly model = signal<GameForm>({ ...emptyForm });
  // Rules: title/genre required, price greater than zero (min 0.01).
  // The API repeats these checks server-side — browser rules are UX,
  // server rules are law.
  protected readonly gameForm = form(this.model, (p) => {
    required(p.title);
    required(p.genre);
    min(p.price, 0.01);
    required(p.releaseDate);
  });
  protected readonly saveError = signal('');

  constructor() {
    this.auth.init(); // finish Entra redirect if we just came back
  }

  protected onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  protected startEdit(game: Game): void {
    this.editingId.set(game.id);
    this.model.set({
      title: game.title, genre: game.genre, price: game.price,
      releaseDate: game.releaseDate, imageUrl: game.imageUrl ?? '',
    });
    this.saveError.set('');
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.model.set({ ...emptyForm });
    this.saveError.set('');
  }

  protected save(): void {
    if (!this.gameForm().valid()) return; // never send known-bad input
    const body = { ...this.model(), imageUrl: this.model().imageUrl || null };
    const id = this.editingId();
    // POST creates (201); PUT updates (204). Then reload from the truth.
    const request = id === null
      ? this.http.post<Game>(API, body)
      : this.http.put(`${API}/${id}`, body);
    request.subscribe({
      next: () => { this.cancelEdit(); this.games.reload(); },
      error: (e) => this.saveError.set(
        e.status === 401 ? 'Sign in first — writes are protected (401).'
        : e.status === 403 ? 'Signed in, but not allowed to write (403).'
        : e.status === 400 ? 'The API rejected that input — check the fields.'
        : e.status === 404 ? 'That game no longer exists.'
        : 'Save failed. Is the API running?'),
    });
  }

  // Ep09 mock checkout: IDs + quantities only, never a client total.
  protected checkout(): void {
    if (this.cart.items().length === 0 || this.placingOrder()) return;
    if (!this.auth.isSignedIn()) { this.auth.signIn(); return; }
    this.placingOrder.set(true);
    this.checkoutError.set('');
    this.http.post<OrderConfirmation>(ORDERS_API, {
      items: this.cart.items().map((i) => ({ gameId: i.gameId, quantity: i.qty })),
      idempotencyKey: this.checkoutKey,
    }).subscribe({
      next: (order) => {
        this.confirmation.set(order);
        this.cart.clear();
        this.checkoutKey = crypto.randomUUID(); // next order, new key
        this.placingOrder.set(false);
      },
      error: (e) => {
        this.placingOrder.set(false);
        this.checkoutError.set(
          e.status === 401 ? 'Sign in first — checkout is protected (401).'
          : e.status === 400 ? 'The API rejected that order — a game may be gone.'
          : 'Checkout failed. Is the API running?');
      },
    });
  }

  protected remove(game: Game): void {
    // Delete asks first, naming the game. No undo button exists.
    if (!confirm(`Delete ${game.title}?`)) return;
    this.http.delete(`${API}/${game.id}`).subscribe({
      next: () => this.games.reload(),
      error: (e) => this.saveError.set(
        e.status === 401 ? 'Sign in first — writes are protected (401).'
        : e.status === 404 ? 'That game was already gone.' : 'Delete failed.'),
    });
  }
}
