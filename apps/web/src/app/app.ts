// The root component: the first thing Angular draws in the browser.
// Standalone means this component lists its own imports — no NgModule needed.
import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
  // OnPush: only re-check this component when its inputs or signals change.
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  // A signal is a value that announces when it changes (Ep06 goes deep).
  protected readonly title = signal('Game Store');
  protected readonly tagline = signal('Build with AI: Full-Stack Game Store');
}
