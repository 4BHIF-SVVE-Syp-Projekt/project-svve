import { Component, inject } from '@angular/core';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-technical-details',
  imports: [ImageSlot, PageTitle],
  templateUrl: './technical-details.html',
  styleUrl: './technical-details.scss',
})
export class TechnicalDetails {
  readonly lang = inject(LanguageService);
  readonly standardUrl = 'https://www.vasutmodellklub.hu/modulszabvanyok/h0-modulszabvany';
}
