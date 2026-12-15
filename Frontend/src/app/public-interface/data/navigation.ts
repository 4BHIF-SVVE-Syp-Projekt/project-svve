import { LocalizedText } from '../../core/language.service';

export interface NavItem {
  label: LocalizedText;
  path?: string;
  children?: NavItem[];
  dividerBefore?: boolean;
}

export const NAVIGATION: NavItem[] = [
  { label: { hu: 'Kezdőlap', de: 'Startseite', en: 'Home' }, path: '/' },
  { label: { hu: 'Rólunk', de: 'Über uns', en: 'About Us' }, path: '/rolunk' },
  {
    label: { hu: 'A mi mini világunk', de: 'Unsere Miniwelt', en: 'Our Mini World' },
    children: [
      { label: { hu: 'Cseszneki várrom', de: 'Burgruine Csesznek', en: 'Csesznek Castle Ruins' }, path: '/cseszneki-varrom' },
      { label: { hu: 'Holdraszállás', de: 'Mondlandung', en: 'Moon Landing' }, path: '/holdraszallas' },
      { label: { hu: 'Parasztudvar', de: 'Bauernhof', en: 'Farmyard' }, path: '/parasztudvar' },
      { label: { hu: 'Rábatamási vasútállomás', de: 'Bahnhof Rábatamási', en: 'Rábatamási Railway Station' }, path: '/rabatamasi-vasutallomas' },
      { label: { hu: 'Sopron állomás felvételi épülete', de: 'Aufnahmsgebäude Bahnhof Sopron', en: 'Sopron Station Building' }, path: '/sopron-allomas-felveteli-epulete' },
      { label: { hu: 'Soproni deltavágány', de: 'Gleisdreieck Sopron', en: 'Sopron Wye Track' }, path: '/soproni-deltavagany' },
      { label: { hu: 'Sopron, Várkerület', de: 'Sopron, Várkerület', en: 'Sopron, Várkerület' }, path: '/varkerulet' },
      { label: { hu: 'Moduljaink műszaki jellemzői', de: 'Technische Daten unserer Module', en: 'Technical Details of Our Modules' }, path: '/moduljaink-muszaki-jellemzoi', dividerBefore: true },
    ],
  },
  { label: { hu: 'Galéria', de: 'Galerie', en: 'Gallery' }, path: '/galeria' },
];
