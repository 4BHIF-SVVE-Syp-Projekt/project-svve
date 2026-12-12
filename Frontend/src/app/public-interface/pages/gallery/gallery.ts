import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GALLERY_ALBUMS, albumCoverPath } from '../../data/gallery';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-gallery',
  imports: [RouterLink, ImageSlot, PageTitle],
  template: `
    <div class="container container-svve page">
      <app-page-title [text]="lang.pick({ hu: 'Galéria', de: 'Galerie', en: 'Gallery' })" />
      <div class="row g-4">
        @for (album of albums; track album.slug) {
          <div class="col-sm-6 col-lg-4">
            <a class="album-card card h-100 text-decoration-none" [routerLink]="['/galeria', album.slug]">
              <app-image-slot [src]="coverPath(album)" [alt]="album.title" ratio="3 / 2" [fit]="true" [showPath]="false" />
              <div class="card-body">
                <h3 class="album-title">{{ album.title }}</h3>
                <span class="text-muted small">
                  {{ album.photoCount }}
                  {{ lang.pick({ hu: 'Fénykép', de: 'Fotos', en: 'Photos' }) }}
                </span>
              </div>
            </a>
          </div>
        }
      </div>
    </div>
  `,
  styles: `
    .page { padding-top: 30px; padding-bottom: 80px; }
    .album-card { border: 1px solid #f1f1f1; transition: box-shadow .2s; }
    .album-card:hover { box-shadow: 0 6px 18px rgba(0, 0, 0, .12); }
    .album-title { font-size: 16px; color: var(--bs-link-color); margin-bottom: .25rem; letter-spacing: 0; }
  `,
})
export class Gallery {
  readonly lang = inject(LanguageService);
  readonly albums = GALLERY_ALBUMS;
  readonly coverPath = albumCoverPath;
}
