import { Component, computed, effect, inject, input } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { findMiniWorldPage } from '../../data/mini-world';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { NotFound } from '../not-found/not-found';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-mini-world-page',
  imports: [ImageSlot, PageTitle, NotFound],
  templateUrl: './mini-world-page.html',
  styleUrl: './mini-world-page.scss',
})
export class MiniWorldPage {
  readonly lang = inject(LanguageService);
  readonly slug = input.required<string>();
  readonly entry = computed(() => findMiniWorldPage(this.slug()));
  private readonly title = inject(Title);

  constructor() {
    effect(() => {
      const entry = this.entry();
      this.title.setTitle(
        entry
          ? `${this.lang.pick(entry.pageTitle)} – SVVE`
          : `${this.lang.pick({ hu: 'Nem található', de: 'Nicht gefunden', en: 'Not Found' })} – SVVE`,
      );
    });
  }
}
