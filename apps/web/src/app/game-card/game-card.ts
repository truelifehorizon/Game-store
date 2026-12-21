// Ep06 — GameCard: one job, show one game. Standalone + OnPush.
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import type { Game } from '../models/game';

@Component({
  selector: 'app-game-card',
  imports: [CurrencyPipe],
  templateUrl: './game-card.html',
  styleUrl: './game-card.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GameCard {
  // Required input signal: this card can never render half a game.
  readonly game = input.required<Game>();
}
