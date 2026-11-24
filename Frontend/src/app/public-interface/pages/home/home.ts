import { Component } from '@angular/core';
import { ImageSlot } from '../../shared/image-slot/image-slot';
import { PageTitle } from '../../shared/page-title/page-title';

@Component({
  selector: 'app-home',
  imports: [ImageSlot, PageTitle],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home {}
