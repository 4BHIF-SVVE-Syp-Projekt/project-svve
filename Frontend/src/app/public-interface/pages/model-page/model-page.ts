import { Component, computed, effect, inject, input } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { findModel } from '../../data/models';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { NotFound } from '../not-found/not-found';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-model-page',
  imports: [ImageSlot, PageTitle, NotFound],
  templateUrl: './model-page.html',
  styleUrl: './model-page.scss',
})
export class ModelPage {
  readonly lang = inject(LanguageService);
  readonly slug = input.required<string>();
  readonly model = computed(() => findModel(this.slug()));
  private readonly title = inject(Title);

  constructor() {
    effect(() => {
      const model = this.model();
      this.title.setTitle(
        model
          ? `${this.lang.pick(model.pageTitle)} – SVVE`
          : `${this.lang.pick({ hu: 'Nem található', de: 'Nicht gefunden', en: 'Not Found' })} – SVVE`,
      );
    });
  }
}
