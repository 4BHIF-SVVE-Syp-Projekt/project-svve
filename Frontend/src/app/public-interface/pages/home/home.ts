import { Component, inject } from '@angular/core';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-home',
  imports: [ImageSlot, PageTitle],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home {
  readonly lang = inject(LanguageService);
}
