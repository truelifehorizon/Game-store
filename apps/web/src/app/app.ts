// Ep06 — Angular Signals UI.
// Signals are values that announce change; computed derives from them;
// httpResource fetches and exposes value/isLoading/error as signals.
import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { GameCard } from './game-card/game-card';
import type { Game } from './models/game';

@Component({
  selector: 'app-root',
  imports: [GameCard],
  templateUrl: './app.html',
  styleUrl: './app.css',
  // OnPush: re-render only when inputs or signals actually change.
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly title = signal('Game Store');

  // The fetch. The resource owns the request lifecycle; we read signals.
  protected readonly games = httpResource<Game[]>(
    () => 'http://localhost:5000/api/games',
  );

  // Writable signals the user controls.
  protected readonly search = signal('');
  protected readonly genre = signal('All');

  // Genre pills come from the data itself, plus "All".
  protected readonly genres = computed(() => [
    'All',
    ...new Set((this.games.value() ?? []).map((g) => g.genre)),
  ]);

  // Derived, never stale: recalculates when any source signal changes.
  protected readonly filtered = computed(() =>
    (this.games.value() ?? []).filter(
      (g) =>
        g.title.toLowerCase().includes(this.search().toLowerCase()) &&
        (this.genre() === 'All' || g.genre === this.genre()),
    ),
  );

  protected onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }
}
