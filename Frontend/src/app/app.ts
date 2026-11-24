import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from './public-interface/layout/header/header';
import { Footer } from './public-interface/layout/footer/footer';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Header, Footer],
  template: `
    <a class="visually-hidden-focusable" href="#content">Skip to content</a>
    <app-header />
    <main id="content">
      <router-outlet />
    </main>
    <app-footer />
  `,
})
export class App {}
