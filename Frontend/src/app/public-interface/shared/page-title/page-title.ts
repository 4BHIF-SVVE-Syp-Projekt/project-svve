import { Component, input } from '@angular/core';

@Component({
  selector: 'app-page-title',
  template: `
    <h2 class="page-title" [class.text-center]="centered()">{{ text() }}</h2>
    <div class="accent-bar" [class.mx-auto]="centered()"></div>
  `,
  styles: `
    :host { display: block; margin-bottom: 1.5rem; }
    .page-title {
      font-size: 32px;
      text-transform: uppercase;
      margin-bottom: .75rem;
    }
    .accent-bar {
      width: 113px;
      border-top: 3px solid var(--svve-accent);
    }
    .text-center + .accent-bar { width: 55px; }
    @media (max-width: 767.98px) {
      .page-title { font-size: 25px; }
    }
  `,
})
export class PageTitle {
  readonly text = input.required<string>();
  readonly centered = input(false);
}
