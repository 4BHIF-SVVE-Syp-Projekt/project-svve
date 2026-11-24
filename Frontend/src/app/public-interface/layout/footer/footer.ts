import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  template: `
    <footer class="site-footer">
      <div class="container text-center">
        Copyright © {{ year }} Soproni Vasútbarátok és Vasútmodellezők Egyesülete
      </div>
    </footer>
  `,
  styles: `
    .site-footer {
      background: var(--svve-footer-bg);
      color: #d3d3d3;
      font-size: 14px;
      padding: 50px 0;
    }
  `,
})
export class Footer {
  readonly year = new Date().getFullYear();
}
