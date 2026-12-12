import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-login-drawer',
  imports: [FormsModule],
  template: `
    @if (auth.drawerOpen()) {
      <div class="drawer-backdrop" (click)="close()"></div>
    }
    <aside
      class="login-drawer"
      [class.open]="auth.drawerOpen()"
      [attr.aria-hidden]="!auth.drawerOpen()"
      aria-label="Login"
    >
      <div class="drawer-header">
        <h2 class="drawer-title">
          {{ lang.pick({ hu: 'Bejelentkezés', de: 'Anmeldung', en: 'Login' }) }}
        </h2>
        <button
          type="button"
          class="btn-close"
          (click)="close()"
          [attr.aria-label]="lang.pick({ hu: 'Bezárás', de: 'Schließen', en: 'Close' })"
        ></button>
      </div>

      <form class="drawer-body" (ngSubmit)="submit()">
        <div class="mb-3">
          <label for="login-username" class="form-label">
            {{ lang.pick({ hu: 'Felhasználónév', de: 'Benutzername', en: 'Username' }) }}
          </label>
          <input
            id="login-username"
            name="username"
            type="text"
            class="form-control"
            [(ngModel)]="username"
            required
            autocomplete="username"
          />
        </div>

        <div class="mb-3">
          <label for="login-password" class="form-label">
            {{ lang.pick({ hu: 'Jelszó', de: 'Passwort', en: 'Password' }) }}
          </label>
          <input
            id="login-password"
            name="password"
            type="password"
            class="form-control"
            [(ngModel)]="password"
            required
            autocomplete="current-password"
          />
        </div>

        @if (error()) {
          <div class="alert alert-danger py-2" role="alert">
            {{
              lang.pick({
                hu: 'Hibás felhasználónév vagy jelszó.',
                de: 'Ungültiger Benutzername oder Passwort.',
                en: 'Invalid username or password.'
              })
            }}
          </div>
        }

        <button type="submit" class="btn btn-primary w-100">
          {{ lang.pick({ hu: 'Bejelentkezés', de: 'Anmelden', en: 'Log in' }) }}
        </button>
      </form>
    </aside>
  `,
  styles: `
    .drawer-backdrop {
      position: fixed;
      inset: 0;
      background: rgba(0, 0, 0, 0.45);
      z-index: 1040;
    }

    .login-drawer {
      position: fixed;
      top: 0;
      right: 0;
      height: 100vh;
      width: min(360px, 90vw);
      background: #fff;
      box-shadow: -4px 0 24px rgba(0, 0, 0, 0.18);
      z-index: 1050;
      transform: translateX(100%);
      transition: transform 0.25s ease-in-out;
      display: flex;
      flex-direction: column;
      padding: 1.5rem;
    }

    .login-drawer.open {
      transform: translateX(0);
    }

    .drawer-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding-bottom: 1rem;
      border-bottom: 1px solid #e5e5e5;
      margin-bottom: 1.25rem;
    }

    .drawer-title {
      font-size: 1.25rem;
      margin: 0;
      font-weight: 600;
    }

    .drawer-body {
      flex: 1;
    }
  `,
})
export class LoginDrawer {
  readonly auth = inject(AuthService);
  readonly lang = inject(LanguageService);
  private readonly router = inject(Router);

  username = '';
  password = '';
  readonly error = signal(false);

  close(): void {
    this.error.set(false);
    this.auth.closeDrawer();
  }

  submit(): void {
    if (this.auth.login(this.username, this.password)) {
      this.error.set(false);
      this.username = '';
      this.password = '';
      this.router.navigate(['/admin']);
    } else {
      this.error.set(true);
    }
  }
}
