import { LocalizedText } from '../../core/language.service';

export interface MiniWorldImage {
  src: string;
  alt: LocalizedText;
  ratio: string;
}

export interface MiniWorldEntry {
  slug: string;
  pageTitle: LocalizedText;
  heading: LocalizedText;
  lead: LocalizedText[];
  image?: MiniWorldImage;
  body: LocalizedText[];
  views?: number;
}

export const MINI_WORLD_PAGES: MiniWorldEntry[] = [
  {
    slug: 'cseszneki-varrom',
    pageTitle: { hu: 'Cseszneki várrom', de: 'Burgruine Csesznek', en: 'Csesznek Castle Ruins' },
    heading: { hu: 'Csesznek, várrom', de: 'Csesznek, Burgruine', en: 'Csesznek, Castle Ruins' },
    lead: [
      {
        hu: 'Az Észak-Dunántúl egyik legfestőibb várromja a Bakonyban található cseszneki vár.',
        de: 'Eine der malerischsten Burgruinen Nordtransdanubiens ist die Burg Csesznek im Bakony-Gebirge.',
        en: 'One of the most picturesque castle ruins in Northern Transdanubia is Csesznek Castle in the Bakony Mountains.',
      },
      {
        hu: 'A meredek sziklás hegy tetején álló, gótikus vár fő tömegét egy második védőfal veszi körbe. Különlegessége a dél-keleti oldalon álló, fahídon keresztül megközelíthető torony.',
        de: 'Der Hauptteil der gotischen Burg auf einem steilen Felsen ist von einer zweiten Schutzmauer umgeben. Ihre Besonderheit ist der über eine Holzbrücke erreichbare Turm auf der Südostseite.',
        en: 'Standing atop a steep rocky hill, the main mass of the Gothic castle is surrounded by a second defensive wall. Its special feature is the tower on the southeastern side, accessible via a wooden bridge.',
      },
    ],
    image: {
      src: 'images/mini-world/cseszneki-varrom/main.jpg',
      alt: {
        hu: 'A cseszneki várrom makettje',
        de: 'Modell der Burgruine Csesznek',
        en: 'Model of the Csesznek castle ruins',
      },
      ratio: '3 / 4',
    },
    body: [
      {
        hu: 'A várrom kultúrtörténeti jelentőségét növeli, hogy itt forgatták a Valahol Európában című filmet (Radványi Géza, 1947).',
        de: 'Die kulturhistorische Bedeutung der Ruine wird dadurch erhöht, dass hier der Film „Irgendwo in Europa“ (Géza Radványi, 1947) gedreht wurde.',
        en: 'The cultural significance of the ruins is heightened by the fact that the film "Somewhere in Europe" (Géza Radványi, 1947) was shot here.',
      },
      {
        hu: 'A makett a 2015 körüli állapotot mutatja, alapját a szakirodalomban fellelhető rajzi dokumentáció képezi, melyet többszöri bejárás során saját fotódokumentációval egészítettünk ki.',
        de: 'Das Modell zeigt den Zustand um 2015 und basiert auf Zeichnungen aus der Fachliteratur sowie eigener Fotodokumentation.',
        en: 'The model depicts the state around 2015, based on architectural drawings from literature supplemented with our own photo documentation.',
      },
      {
        hu: 'Az 1:87 léptékű modell anyaga polisztirol, csemperagasztó, papír és fapálcikák.',
        de: 'Das Modell im Maßstab 1:87 besteht aus Polystyrol, Fliesenkleber, Papier und Holzstäbchen.',
        en: 'The 1:87 scale model is made of polystyrene, tile adhesive, paper, and wooden sticks.',
      },
    ],
    views: 1534,
  },
  {
    slug: 'holdraszallas',
    pageTitle: { hu: 'Holdraszállás', de: 'Mondlandung', en: 'Moon Landing' },
    heading: { hu: 'Holdraszállás', de: 'Mondlandung', en: 'Moon Landing' },
    lead: [
      {
        hu: 'A modell az ötvenedik évforduló alkalmából a sikeres holdra szállásnak állít emléket, mely az emberiség legnagyszerűbb tudományos eredményei közé sorolt, máig ható teljesítmény.',
        de: 'Das Modell erinnert anlässlich des 50. Jahrestages an die erfolgreiche Mondlandung, die zu den größten wissenschaftlichen Errungenschaften der Menschheit zählt.',
        en: 'Created for the 50th anniversary, this model commemorates the successful Moon landing, one of humanity’s greatest scientific achievements.',
      },
    ],
    image: {
      src: 'images/mini-world/holdraszallas/main.jpg',
      alt: {
        hu: 'A holdraszállás makettje',
        de: 'Modell der Mondlandung',
        en: 'Model of the Moon landing',
      },
      ratio: '3 / 4',
    },
    body: [
      {
        hu: 'Az Apollo-program ötödik űrutazókkal végrehajtott repülése az Apollo–11 volt. 1969. július 20-án Neil Armstrong és Edwin Aldrin sima leszállást teljesítettek a Mare Tranquillitatison, míg Michael Collins Hold körüli pályán keringett.',
        de: 'Apollo 11 war der fünfte bemannte Flug des Apollo-Programms. Am 20. Juli 1969 landeten Neil Armstrong und Edwin Aldrin auf dem Mare Tranquillitatis, während Michael Collins den Mond umkreiste.',
        en: 'Apollo 11 was the fifth crewed mission of the Apollo program. On July 20, 1969, Neil Armstrong and Edwin Aldrin landed on Mare Tranquillitatis while Michael Collins orbited the Moon.',
      },
      {
        hu: 'A modellen a parancsnoki űrhajó és a holdkomp Revell modell (M=1:90), az eseményt a földről figyelő csillagász távcsöve drótdarabkákból készült.',
        de: 'Das Kommandomodul und die Mondlandefähre sind Revell-Modelle (M=1:90), das Teleskop des beobachtenden Astronomen wurde aus Drahtstücken gefertigt.',
        en: 'The command module and lunar lander are Revell models (1:90 scale), while the telescope of the astronomer watching from Earth is made from wire pieces.',
      },
    ],
    views: 1152,
  },
  {
    slug: 'parasztudvar',
    pageTitle: { hu: 'Parasztudvar', de: 'Bauernhof', en: 'Farmyard' },
    heading: { hu: 'Parasztudvar', de: 'Bauernhof', en: 'Farmyard' },
    lead: [
      {
        hu: 'A parasztudvarunk egy nyíltvonali modulon helyezkedik el, mely kevésbé megszokott módon 1 méter mély és fél méter széles (szemben a jobban megszokott 1 m hosszú, fél méter mély modulokkal).',
        de: 'Unser Bauernhof befindet sich auf einem Streckenmodul, das ungewöhnlicherweise 1 Meter tief und einen halben Meter breit ist.',
        en: 'Our farmyard is located on an open-line module that is unusually 1 meter deep and half a meter wide.',
      },
    ],
    image: {
      src: 'images/mini-world/parasztudvar/main.jpg',
      alt: {
        hu: 'A parasztudvar modul',
        de: 'Das Bauernhof-Modul',
        en: 'The farmyard module',
      },
      ratio: '4 / 3',
    },
    body: [
      {
        hu: 'Ezen a modulon az állatokon, terményeken, földeken és megvilágított épületeken kívül egy mozgó kaszáló ember és egy András-kereszttel “biztosított” vasúti átjáró is helyet kapott.',
        de: 'Auf diesem Modul gibt es neben Tieren, Ernten, Feldern und beleuchteten Gebäuden auch einen sich bewegenden Mäher und einen mit Andreaskreuz gesicherten Bahnübergang.',
        en: 'In addition to animals, crops, fields, and illuminated buildings, this module features a moving figure mowing grass and a railway crossing marked with a St. Andrew’s cross.',
      },
    ],
    views: 1079,
  },
  {
    slug: 'rabatamasi-vasutallomas',
    pageTitle: { hu: 'Rábatamási vasútállomás', de: 'Bahnhof Rábatamási', en: 'Rábatamási Railway Station' },
    heading: { hu: 'Rábatamási állomás', de: 'Bahnhof Rábatamási', en: 'Rábatamási Station' },
    lead: [
      {
        hu: 'Ezen modell a Győr-Sopron vasútvonalon álló Rábatamási vasútállomást hivatott lekövetni, melynek felvételi épülete a hetvenes évek jellegzetes, modern stílusú felvételi épülete.',
        de: 'Dieses Modell bildet den Bahnhof Rábatamási an der Strecke Győr–Sopron nach, dessen Aufnahmsgebäude im typischen modernen Stil der 1970er Jahre errichtet wurde.',
        en: 'This model depicts Rábatamási railway station on the Győr–Sopron line, featuring a characteristic 1970s modern station building.',
      },
      {
        hu: 'Karakteres elemei a lapostetős tömeg, a klinkertégla-burkolat a vasbeton lamellák és a peron irányába nyíló nagy üvegfelületek.',
        de: 'Charakteristische Elemente sind das Flachdach, die Klinkerverkleidung, die Stahlbetonlamellen und die großen Glasflächen zum Bahnsteig hin.',
        en: 'Its characteristic elements include the flat-roofed mass, clinker brick cladding, reinforced concrete louvers, and large glass surfaces facing the platform.',
      },
    ],
    body: [
      {
        hu: 'Az épület felmérésére 2017 októberében került sor, így a modell is ezt az állapotot tükrözi. A modell kartonból, papírból, farostlemezből készült, és a váróterem belső tere is megmodellezésre került.',
        de: 'Das Gebäude wurde im Oktober 2017 vermessen. Das Modell besteht aus Karton, Papier und Hartfaserplatten, einschließlich der Inneneinrichtung des Wartesaals.',
        en: 'The building was surveyed in October 2017. The model is made of cardboard, paper, and fiberboard, including the interior of the waiting room.',
      },
      {
        hu: 'Az állomáshoz tartozik néhány fiktív modul is: egy fűtőház fordítókoronggal, egy sörgyár rakodóvágányokkal, egy családi házas utcarészlet mozgó biciklisekkel és egy oltás alatt álló, égő ház.',
        de: 'Zum Bahnhof gehören auch fiktive Module: ein Lokschuppen mit Drehscheibe, eine Brauerei mit Ladegleisen, eine Straße mit bewegten Radfahrern und ein brennendes Haus im Löscheinsatz.',
        en: 'The station also includes fictional modules: a roundhouse with turntable, a brewery with sidings, a residential street with moving cyclists, and a burning house being extinguished.',
      },
    ],
    views: 1318,
  },
  {
    slug: 'sopron-allomas-felveteli-epulete',
    pageTitle: { hu: 'Sopron állomás felvételi épülete', de: 'Aufnahmsgebäude Bahnhof Sopron', en: 'Sopron Station Building' },
    heading: { hu: 'Sopron állomás felvételi épülete', de: 'Aufnahmsgebäude Bahnhof Sopron', en: 'Sopron Station Building' },
    lead: [
      {
        hu: 'A soproni GySEV pályaudvar 1975-re lett készen, tervezője Szánthó Gyula volt. Az épület a hetvenes évek jellegzetes szerkezeti kialakításával és formáival készült.',
        de: 'Der GySEV-Bahnhof in Sopron wurde 1975 nach Plänen von Gyula Szánthó fertiggestellt und zeigt die charakteristische Architektur der 1970er Jahre.',
        en: 'The GySEV railway station in Sopron was completed in 1975, designed by Gyula Szánthó, featuring the characteristic structural design of the 1970s.',
      },
    ],
    body: [
      {
        hu: 'Az 1:87 léptékű állomásépület hossza a terepasztalon több, mint két méter. A maketthez az épület terveit a GySEV bocsátotta rendelkezésünkre.',
        de: 'Das Bahnhofsgebäude im Maßstab 1:87 ist auf der Anlage über zwei Meter lang. Die Baupläne stellte die GySEV zur Verfügung.',
        en: 'The 1:87 scale station building is over two meters long on the layout. The architectural plans were provided by GySEV.',
      },
      {
        hu: 'A makett vázát 2 mm vastag plexi lapok alkotják, a várócsarnok belső terét is hűen leképeztük, és a perontető alatt utasok sokasága várja az érkező vonatokat.',
        de: 'Das Grundgerüst besteht aus 2 mm starkem Plexiglas; auch der Innenraum der Wartehalle wurde detailgetreu nachgebildet.',
        en: 'The frame is made of 2 mm thick plexiglass, with the waiting hall interior faithfully recreated and passengers waiting under the platform canopy.',
      },
    ],
  },
  {
    slug: 'soproni-deltavagany',
    pageTitle: { hu: 'Soproni deltavágány', de: 'Gleisdreieck Sopron', en: 'Sopron Wye Track' },
    heading: { hu: 'Sopron, deltavágány', de: 'Sopron, Gleisdreieck', en: 'Sopron, Wye Track' },
    lead: [
      {
        hu: 'A deltavágány három különböző irányból érkező vasútvonal összekötésére szolgál. Sopronban az állomás keleti végén elágazó győri és a rendezőpályaudvarra vezető vonalakat kapcsolja össze.',
        de: 'Das Gleisdreieck verbindet drei aus verschiedenen Richtungen kommende Bahnstrecken am östlichen Ende des Bahnhofs Sopron.',
        en: 'The wye track connects three railway lines arriving from different directions at the eastern end of Sopron station.',
      },
    ],
    body: [
      {
        hu: 'A delta háromszögén vezet keresztül a Kőszegi úti aluljáró közúti és kerékpáros útvonala. A három modulból álló maketten ábrázoltuk az aluljárót, a vasúti hidakat és klubházunkat is.',
        de: 'Durch das Dreieck führt die Straßen- und Fahrradunterführung der Kőszegi út. Das dreiteilige Modul zeigt auch die Brücken und unser Vereinsheim.',
        en: 'The Kőszegi út road and bicycle underpass runs through the triangle. The three-module layout also depicts the railway bridges and our clubhouse.',
      },
    ],
    views: 1019,
  },
  {
    slug: 'varkerulet',
    pageTitle: { hu: 'Várkerület modul', de: 'Modul Várkerület', en: 'Várkerület Module' },
    heading: { hu: 'Sopron, Várkerület', de: 'Sopron, Várkerület', en: 'Sopron, Várkerület' },
    lead: [
      {
        hu: 'A soproni várkerület a római alapokon álló középkori városfal külső oldalára épült házak mentén alakult ki a XVIII-XIX. században.',
        de: 'Der Soproner Várkerület entstand im 18.–19. Jahrhundert entlang der Häuser an der Außenseite der mittelalterlichen Stadtmauer auf römischen Fundamenten.',
        en: 'Sopron’s Várkerület developed in the 18th–19th centuries along the houses built on the outer side of the medieval city wall standing on Roman foundations.',
      },
    ],
    image: {
      src: 'images/mini-world/varkerulet/main.jpg',
      alt: {
        hu: 'A Várkerület modul',
        de: 'Das Modul Várkerület',
        en: 'The Várkerület module',
      },
      ratio: '3 / 2',
    },
    body: [
      {
        hu: 'A modell a Várkerület Széchenyi tér és Mária-oszlop közötti szakaszát mutatja be 1:87 méretarányban, a nagyrondellával, a Szent György-templom tornyával és a villamosvonallal.',
        de: 'Das Modell zeigt den Abschnitt zwischen Széchenyi-Platz und Mariensäule im Maßstab 1:87 mit dem Großen Rondell, dem Turm der St.-Georgs-Kirche und der Straßenbahnlinie.',
        en: 'The model depicts the section between Széchenyi Square and the Mary Column in 1:87 scale, including the Great Rondella, St. George’s Church tower, and the tram line.',
      },
      {
        hu: 'A Várkerület alatt hatvágányos árnyékpályaudvart alakítottunk ki, ahol hosszú szerelvények tárolhatók.',
        de: 'Unter dem Várkerület befindet sich ein sechsgleisiger Schattenbahnhof zur Abstellung langer Züge.',
        en: 'Beneath Várkerület we built a six-track shadow yard for storing long train sets.',
      },
    ],
    views: 586,
  },
];

export function findMiniWorldPage(slug: string): MiniWorldEntry | undefined {
  return MINI_WORLD_PAGES.find(entry => entry.slug === slug);
}
