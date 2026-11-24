import { Component, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { filter } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NAVIGATION, NavItem } from '../../data/navigation';
import { ImageSlot } from '../../shared/image-slot/image-slot';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive, ImageSlot],
  templateUrl: './header.html',
  styleUrl: './header.scss',
})
export class Header {
  readonly items = NAVIGATION;
  readonly menuOpen = signal(false);
  readonly openDropdown = signal<string | null>(null);

  constructor() {
    inject(Router).events
      .pipe(filter(event => event instanceof NavigationEnd), takeUntilDestroyed())
      .subscribe(() => this.closeAll());
  }

  toggleMenu(): void {
    this.menuOpen.update(open => !open);
  }

  toggleDropdown(item: NavItem): void {
    this.openDropdown.update(current => (current === item.label ? null : item.label));
  }

  isDropdownOpen(item: NavItem): boolean {
    return this.openDropdown() === item.label;
  }

  closeAll(): void {
    this.menuOpen.set(false);
    this.openDropdown.set(null);
  }
}
