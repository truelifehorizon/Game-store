// Ep09 — the cart store: one source of truth for cart state.
// State is what the app remembers right now. Pages ask this store
// to change it; the badge, cart panel, and checkout all read it.
import { Injectable, computed, effect, signal } from '@angular/core';
import type { Game } from '../models/game';

export interface CartItem {
  gameId: number;
  title: string;
  price: number; // display only — the API recalculates at checkout
  qty: number;
}

const STORAGE_KEY = 'game-store-cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  // One writable signal owns the list. Every change makes a NEW
  // array: Signals notice new values reliably.
  readonly items = signal<CartItem[]>(this.restore());

  // Computed, never stored: derived values cannot drift.
  readonly count = computed(() =>
    this.items().reduce((n, i) => n + i.qty, 0));
  readonly total = computed(() =>
    this.items().reduce((s, i) => s + i.price * i.qty, 0));

  constructor() {
    // Persist through refreshes (localStorage = browser storage).
    effect(() => localStorage.setItem(STORAGE_KEY, JSON.stringify(this.items())));
  }

  private restore(): CartItem[] {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      return raw ? (JSON.parse(raw) as CartItem[]) : [];
    } catch {
      return []; // corrupt storage should never break the store
    }
  }

  add(game: Game): void {
    const existing = this.items().find((i) => i.gameId === game.id);
    this.items.set(
      existing
        ? this.items().map((i) =>
            i.gameId === game.id ? { ...i, qty: i.qty + 1 } : i)
        : [...this.items(),
           { gameId: game.id, title: game.title, price: game.price, qty: 1 }],
    );
  }

  remove(gameId: number): void {
    this.items.set(this.items().filter((i) => i.gameId !== gameId));
  }

  setQty(gameId: number, qty: number): void {
    // Zero copies is not a cart item, it is a goodbye.
    if (qty <= 0) return this.remove(gameId);
    this.items.set(this.items().map((i) =>
      i.gameId === gameId ? { ...i, qty } : i));
  }

  clear(): void {
    this.items.set([]);
  }
}
