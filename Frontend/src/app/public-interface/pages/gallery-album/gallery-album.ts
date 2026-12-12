import { Component, computed, effect, HostListener, inject, input, signal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { albumPhotoPath, findAlbum, PHOTOS_PER_PAGE } from '../../data/gallery';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { NotFound } from '../not-found/not-found';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-gallery-album',
  imports: [RouterLink, ImageSlot, PageTitle, NotFound],
  templateUrl: './gallery-album.html',
  styleUrl: './gallery-album.scss',
})
export class GalleryAlbum {
  readonly lang = inject(LanguageService);
  readonly album = input.required<string>();
  readonly data = computed(() => findAlbum(this.album()));
  readonly page = signal(1);
  readonly openPhoto = signal<number | null>(null);

  readonly pageCount = computed(() => Math.max(1, Math.ceil((this.data()?.photoCount ?? 0) / PHOTOS_PER_PAGE)));
  readonly pages = computed(() => Array.from({ length: this.pageCount() }, (_, i) => i + 1));
  readonly photos = computed(() => {
    const album = this.data();
    if (!album) {
      return [];
    }
    const first = (this.page() - 1) * PHOTOS_PER_PAGE + 1;
    const last = Math.min(album.photoCount, first + PHOTOS_PER_PAGE - 1);
    return Array.from({ length: last - first + 1 }, (_, i) => first + i);
  });

  private readonly title = inject(Title);

  constructor() {
    effect(() => {
      const album = this.data();
      this.title.setTitle(album ? `${album.title} – Galéria – SVVE` : 'Nem található – SVVE');
    });
  }

  photoPath(index: number): string {
    const album = this.data();
    return album ? albumPhotoPath(album, index) : '';
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.pageCount()) {
      this.page.set(page);
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  }

  showPhoto(index: number): void {
    this.openPhoto.set(index);
  }

  closePhoto(): void {
    this.openPhoto.set(null);
  }

  stepPhoto(direction: number): void {
    const current = this.openPhoto();
    const total = this.data()?.photoCount ?? 0;
    if (current === null || total === 0) {
      return;
    }
    this.openPhoto.set(((current - 1 + direction + total) % total) + 1);
  }

  @HostListener('document:keydown', ['$event'])
  handleKey(event: KeyboardEvent): void {
    if (this.openPhoto() === null) {
      return;
    }
    if (event.key === 'Escape') {
      this.closePhoto();
    } else if (event.key === 'ArrowRight') {
      this.stepPhoto(1);
    } else if (event.key === 'ArrowLeft') {
      this.stepPhoto(-1);
    }
  }
}
