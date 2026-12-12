import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  readonly isLoggedIn = signal(false);
  readonly drawerOpen = signal(false);

  openDrawer(): void {
    this.drawerOpen.set(true);
  }

  closeDrawer(): void {
    this.drawerOpen.set(false);
  }

  login(username: string, password: string): boolean {
    if (username.trim() === 'admin' && password === 'admin') {
      this.isLoggedIn.set(true);
      this.drawerOpen.set(false);
      return true;
    }
    return false;
  }

  logout(): void {
    this.isLoggedIn.set(false);
  }
}
