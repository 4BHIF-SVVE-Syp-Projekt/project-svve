import { Component, effect, input, signal } from '@angular/core';

@Component({
  selector: 'app-image-slot',
  template: `
    @if (missing()) {
      <div class="placeholder-box" [style.aspect-ratio]="ratio()" role="img" [attr.aria-label]="alt()">
        <i class="bi bi-image"></i>
        @if (showPath()) {
          <code>{{ src() }}</code>
        }
      </div>
    } @else {
      <img [src]="src()" [alt]="alt()" [class]="imgClass()" [style.aspect-ratio]="fit() ? ratio() : null"
           loading="lazy" (error)="missing.set(true)" />
    }
  `,
  styles: `
    :host { display: block; }
    img { display: block; width: 100%; height: auto; }
    img.fit { object-fit: cover; }
    .placeholder-box {
      width: 100%;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: .5rem;
      padding: .75rem;
      background: repeating-linear-gradient(45deg, #e9ecef, #e9ecef 12px, #dee2e6 12px, #dee2e6 24px);
      color: #6c757d;
      border-radius: 4px;
      text-align: center;
    }
    .placeholder-box i { font-size: 2.5rem; }
    .placeholder-box code { font-size: .75rem; color: #495057; word-break: break-all; }
  `,
})
export class ImageSlot {
  readonly src = input.required<string>();
  readonly alt = input('');
  readonly ratio = input('4 / 3');
  readonly fit = input(false);
  readonly showPath = input(true);
  readonly missing = signal(false);

  constructor() {
    effect(() => {
      this.src();
      this.missing.set(false);
    });
  }

  imgClass(): string {
    return this.fit() ? 'fit' : '';
  }
}
