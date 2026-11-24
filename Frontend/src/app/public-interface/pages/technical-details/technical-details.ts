import { Component } from '@angular/core';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';

@Component({
  selector: 'app-technical-details',
  imports: [ImageSlot, PageTitle],
  templateUrl: './technical-details.html',
  styleUrl: './technical-details.scss',
})
export class TechnicalDetails {
  readonly standardUrl = 'https://www.vasutmodellklub.hu/modulszabvanyok/h0-modulszabvany';
}
