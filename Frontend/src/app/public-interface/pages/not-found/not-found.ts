import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageTitle } from '../../shared/page-title/page-title';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink, PageTitle],
  template: `
    <div class="container container-svve py-5">
      <app-page-title [text]="lang.pick({ hu: 'Az oldal nem található', de: 'Seite nicht gefunden', en: 'Page Not Found' })" />
      <p>{{ lang.pick({ hu: 'A keresett oldal nem létezik.', de: 'Die gesuchte Seite existiert nicht.', en: 'The requested page does not exist.' }) }}</p>
      <a class="btn btn-svve" routerLink="/">
        {{ lang.pick({ hu: 'Vissza a kezdőlapra', de: 'Zurück zur Startseite', en: 'Back to Home' }) }}
      </a>
    </div>
  `,
})
export class NotFound {
  readonly lang = inject(LanguageService);
}
