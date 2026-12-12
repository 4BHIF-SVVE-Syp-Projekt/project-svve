import { Component, inject } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';
import { LanguageService } from '../../../core/language.service';

@Component({
  selector: 'app-about-us',
  imports: [ImageSlot, PageTitle],
  templateUrl: './about-us.html',
  styleUrl: './about-us.scss',
})
export class AboutUs {
  readonly lang = inject(LanguageService);
  readonly statutesPdf = 'documents/2019.05.04-Alapszabaly.pdf';
  readonly mapUrl = inject(DomSanitizer).bypassSecurityTrustResourceUrl(
    'https://maps.google.com/maps?q=Sopron%2C%20K%C5%91szegi%20%C3%BAt%2020.&t=m&z=15&output=embed&iwloc=near',
  );
}
