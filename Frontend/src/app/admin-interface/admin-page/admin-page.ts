import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LanguageService } from '../../core/language.service';

@Component({
  selector: 'app-admin-page',
  imports: [RouterLink],
  template: `
    <section class="admin-picture-section py-5">
      <div class="container text-center">
        <p class="mb-4">
          <a routerLink="/admin/users" class="btn btn-primary">
            <i class="bi bi-people"></i>
            {{ lang.pick({ hu: 'Felhasználók kezelése', de: 'Benutzer verwalten', en: 'Manage users' }) }}
          </a>
        </p>
        <img
          src="images/admin-dog.jpg"
          alt="Admin"
          class="img-fluid rounded shadow"
          style="max-height: 75vh; object-fit: contain;"
        />
      </div>
    </section>
  `,
})
export class AdminPage {
  readonly lang = inject(LanguageService);
}
