export interface NavItem {
  label: string;
  path?: string;
  children?: NavItem[];
}

export const NAVIGATION: NavItem[] = [
  { label: 'Kezdőlap', path: '/' },
  { label: 'Rólunk', path: '/rolunk' },
  {
    label: 'A mi mini világunk',
    children: [
      { label: 'Cseszneki várrom', path: '/cseszneki-varrom' },
      { label: 'Holdraszállás', path: '/holdraszallas' },
      { label: 'Parasztudvar', path: '/parasztudvar' },
      { label: 'Rábatamási vasútállomás', path: '/rabatamasi-vasutallomas' },
      { label: 'Sopron állomás felvételi épülete', path: '/sopron-allomas-felveteli-epulete' },
      { label: 'Soproni deltavágány', path: '/soproni-deltavagany' },
      { label: 'Sopron, Várkerület', path: '/varkerulet' },
      { label: 'Moduljaink műszaki jellemzői', path: '/moduljaink-muszaki-jellemzoi' },
    ],
  },
  { label: 'Galéria', path: '/galeria' },
];
