import { Component, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { filter } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NAVIGATION, NavItem } from '../../data/navigation';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { AuthService } from '../../../core/auth.service';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive, ImageSlot],
  templateUrl: './header.html',
  styleUrl: './header.scss',
})
export class Header {
  readonly auth = inject(AuthService);
  readonly lang = inject(LanguageService);
  private readonly router = inject(Router);

  readonly items = NAVIGATION;
  readonly menuOpen = signal(false);
  readonly openDropdown = signal<string | null>(null);

  constructor() {
    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd), takeUntilDestroyed())
      .subscribe(() => this.closeAll());
  }

  toggleMenu(): void {
    this.menuOpen.update(open => !open);
  }

  toggleDropdown(item: NavItem): void {
    const key = item.label.hu;
    this.openDropdown.update(current => (current === key ? null : key));
  }

  isDropdownOpen(item: NavItem): boolean {
    return this.openDropdown() === item.label.hu;
  }

  toggleLangDropdown(): void {
    this.openDropdown.update(current => (current === '__lang__' ? null : '__lang__'));
  }

  isLangDropdownOpen(): boolean {
    return this.openDropdown() === '__lang__';
  }

  selectLang(code: 'hu' | 'de' | 'en'): void {
    this.lang.setLang(code);
    this.openDropdown.set(null);
  }

  openLogin(): void {
    this.closeAll();
    this.auth.openDrawer();
  }

  logout(): void {
    this.auth.logout();
    this.closeAll();
    this.router.navigate(['/']);
  }

  closeAll(): void {
    this.menuOpen.set(false);
    this.openDropdown.set(null);
  }
}
