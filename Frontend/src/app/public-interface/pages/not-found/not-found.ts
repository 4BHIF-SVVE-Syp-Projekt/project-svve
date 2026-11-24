import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageTitle } from '../../shared/page-title/page-title';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink, PageTitle],
  template: `
    <div class="container container-svve py-5">
      <app-page-title text="Az oldal nem található" />
      <p>A keresett oldal nem létezik.</p>
      <a class="btn btn-svve" routerLink="/">Vissza a kezdőlapra</a>
    </div>
  `,
})
export class NotFound {}
