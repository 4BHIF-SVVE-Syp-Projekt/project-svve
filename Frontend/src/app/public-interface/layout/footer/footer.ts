import { Component, inject } from '@angular/core';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-footer',
  template: `
    <footer class="site-footer">
      <div class="container text-center">
        Copyright © {{ year }}
        {{
          lang.pick({
            hu: 'Soproni Vasútbarátok és Vasútmodellezők Egyesülete',
            de: 'Verein der Eisenbahnfreunde und Modelleisenbahner Sopron',
            en: 'Sopron Railway Friends and Modelers Association'
          })
        }}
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
  readonly lang = inject(LanguageService);
  readonly year = new Date().getFullYear();
}
