import { Routes } from '@angular/router';
import { Home } from './public-interface/pages/home/home';
import { AboutUs } from './public-interface/pages/about-us/about-us';
import { MiniWorldPage } from './public-interface/pages/mini-world-page/mini-world-page';
import { TechnicalDetails } from './public-interface/pages/technical-details/technical-details';
import { Gallery } from './public-interface/pages/gallery/gallery';
import { GalleryAlbum } from './public-interface/pages/gallery-album/gallery-album';
import { NotFound } from './public-interface/pages/not-found/not-found';
import { AdminPage } from './admin-interface/admin-page/admin-page';
import { UserManagement } from './admin-interface/user-management/user-management';
import { authGuard } from './core/auth.guard';

const siteTitle = 'SVVE';

export const routes: Routes = [
  { path: '', component: Home, title: 'SVVE – Soproni Vasútbarátok és Vasútmodellezők Egyesülete' },
  { path: 'rolunk', component: AboutUs, title: `Rólunk – ${siteTitle}` },
  { path: 'moduljaink-muszaki-jellemzoi', component: TechnicalDetails, title: `Moduljaink műszaki jellemzői – ${siteTitle}` },
  { path: 'galeria', component: Gallery, title: `Galéria – ${siteTitle}` },
  { path: 'galeria/:album', component: GalleryAlbum, title: `Galéria – ${siteTitle}` },
  { path: 'admin', component: AdminPage, canActivate: [authGuard], title: `Admin – ${siteTitle}` },
  { path: 'admin/users', component: UserManagement, canActivate: [authGuard], title: `Felhasználók – ${siteTitle}` },
  { path: ':slug', component: MiniWorldPage },
  { path: '**', component: NotFound, title: `Nem található – ${siteTitle}` },
];
