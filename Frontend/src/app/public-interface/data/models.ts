export interface ModelImage {
  src: string;
  alt: string;
  ratio: string;
}

export interface ModelEntry {
  slug: string;
  pageTitle: string;
  heading: string;
  lead: string[];
  image?: ModelImage;
  body: string[];
  views?: number;
}

export const MODELS: ModelEntry[] = [
  {
    slug: 'cseszneki-varrom',
    pageTitle: 'Cseszneki várrom',
    heading: 'Csesznek, várrom',
    lead: [
      'Az Észak-Dunántúl egyik legfestőibb várromja a Bakonyban található cseszneki vár.',
      'A meredek sziklás hegy tetején álló, gótikus vár fő tömegét egy második védőfal veszi körbe. Különlegessége a dél-keleti oldalon álló, fahídon keresztül megközelíthető torony.',
    ],
    image: { src: 'images/mini-world/cseszneki-varrom/main.jpg', alt: 'A cseszneki várrom makettje', ratio: '3 / 4' },
    body: [
      'A várrom kultúrtörténeti jelentőségét növeli, hogy itt forgatták a Valahol Európában című filmet (Radványi Géza, 1947).',
      'A makett a 2015 körüli állapotot mutatja, alapját a szakirodalomban fellelhető rajzi dokumentáció képezi, melyet többszöri bejárás során saját fotódokumentációval egészítettünk ki.',
      'A nyugati oldalon melléképületek romjai és a felújításkor fontos szerepet játszó, nyerstégla homlokzatú felvonulási épület is látható a modellen. Az észak-nyugati oldalon álló, ma már romos állapotú, de így is festői elemként megjelenő barokk kori óratorony a valóságoshoz képest közelebb került elhelyezésre.',
      'Az 1:87 léptékű modell anyaga polisztirol, csemperagasztó, papír és fapálcikák. A rendszeresen megrendezésre kerülő várjátékok rendezvénysorozat keretében a parkoló mellett gyülekező jelmezesek a turisták szórakoztatására éppen egy csatajelenet előadására készülnek.',
    ],
    views: 1534,
  },
  {
    slug: 'holdraszallas',
    pageTitle: 'Holdraszállás',
    heading: 'Holdraszállás',
    lead: [
      'A modell az ötvenedik évforduló alkalmából a sikeres holdra szállásnak állít emléket, mely az emberiség legnagyszerűbb tudományos eredményei közé sorolt, máig ható teljesítmény.',
    ],
    image: { src: 'images/mini-world/holdraszallas/main.jpg', alt: 'A holdraszállás makettje', ratio: '3 / 4' },
    body: [
      'Az Apollo-program ötödik űrutazókkal végrehajtott repülése az Apollo–11 volt. Az első kísérlet a holdra szállásra, amely egyben az első sikeres holdra szállás is lett. A holdprogram fő célkitűzése 1969. július 20-án teljesült, amikor Neil Armstrong és Edwin Aldrin sima leszállást teljesítettek a Mare Tranquillitatison (Nyugalom Tengerén), a Hold innenső oldalának egyik lávasíkságán. Később 2 óra 31 perc 40 másodperces időtartamú holdsétát tett a két űrhajós, amelyen 21,55 kg holdkőzet- és holdpormintát gyűjtöttek. Az expedíció harmadik tagja Michael Collins volt, aki Hold körüli pályán keringett a parancsnoki űrhajóval, míg két társa a holdkomppal (LM) leszállt a felszínre. (Forrás: Wikipedia)',
      'A modellen a parancsnoki űrhajó és a holdkomp Revell modell (M=1:90), az eseményt a földről figyelő csillagász távcsöve drótdarabkákból készült.',
    ],
    views: 1152,
  },
  {
    slug: 'parasztudvar',
    pageTitle: 'Parasztudvar',
    heading: 'Parasztudvar',
    lead: [
      'A parasztudvarunk egy nyíltvonali modulon helyezkedik el, mely kevésbé megszokott módon 1 méter mély és fél méter széles (szemben a jobban megszokott 1 m hosszú, fél méter mély modulokkal).',
    ],
    image: { src: 'images/mini-world/parasztudvar/main.jpg', alt: 'A parasztudvar modul', ratio: '4 / 3' },
    body: [
      'Ezen a modulon az állatokon, terményeken, földeken és megvilágított épületeken kívül egy mozgó kaszáló ember és egy András-kereszttel “biztosított” vasúti átjáró is helyet kapott.',
    ],
    views: 1079,
  },
  {
    slug: 'rabatamasi-vasutallomas',
    pageTitle: 'Rábatamási vasútállomás',
    heading: 'Rábatamási állomás',
    lead: [
      'Ezen modell a Győr-Sopron vasútvonalon álló Rábatamási vasútállomást hivatott lekövetni, melynek felvételi épülete a hetvenes évek jellegzetes, modern stílusú felvételi épülete.',
      'Karakteres elemei a lapostetős tömeg, a klinkertégla-burkolat a vasbeton lamellák és a peron irányába nyíló nagy üvegfelületek.',
    ],
    body: [
      'Az épület felmérésére 2017 októberében került sor, így a modell is ezt az állapotot tükrözi.',
      'A modell kartonból, papírból, farostlemezből készült. Érdekessége, hogy a váróterem belső tere is megmodellezésre került.',
      'Az állomáshoz tartozik néhány fiktív modul is: egy fűtőház fordítókoronggal, egy sörgyár rakodóvágányokkal, egy családi házas utcarészlet mozgó biciklisekkel és egy oltás alatt álló, égő ház.',
      'A vágányzat 2,5 mm magasságú sínanyagból készült, váltói – a modellezésben nagynak számító – 1524 mm rádiusszal rendelkeznek, melyek mozgatásáról szervómotorok és hozzájuk tartozó digitális dekóderek gondoskodnak.',
      'A modulon egyedi, rézből készült fényjelzők lettek elhelyezve, melyek a könnyebb karbantartás végett egy foglalaton keresztül a modul alatti, saját fejlesztésű, mikrokontroller vezérlésű jelződekóderekhez csatlakoznak. A bejárati jelző szoftverei úgy lettek kialakítva, hogy állomáson belüli szembemenesztés a modulon nem lehetséges. Előjelzésük a váltók állásának függvényében a következő (kijárati) jelző állásának megfelelően lesz kivezérelve.',
    ],
    views: 1318,
  },
  {
    slug: 'sopron-allomas-felveteli-epulete',
    pageTitle: 'Sopron állomás felvételi épülete',
    heading: 'Sopron állomás felvételi épülete',
    lead: [
      'A soproni GySEV pályaudvar a XIX. századi, többször átalakított, a háborús sérüléseket követően még megújított historizáló épület elbontása után 1975-re lett készen, tervezője Szánthó Gyula volt. Az épület a hetvenes évek jellegzetes szerkezeti kialakításával és formáival készült: az előregyártott vasbeton vázas szerkezet tégla kitöltőfalazatai a homlokzatokon kerámia burkolatot kaptak. Egyedi acél rácsos tartós szerkezet a várócsarnok lefedése, melynek ívesen formált konzolos túlnyúlása az épület meghatározó eleme.',
    ],
    body: [
      'A vágányok és az utca felé egyaránt nagy méretű üvegfalakkal megnyitott csarnok a korszak kiemelkedő térkompozíciója a városban. A hosszú épület horizontális jellegét az utcai fronton az óratorony ikerpillére, a vágányok oldalán pedig az irányítótorony függőleges motívuma ellensúlyozza. Az épület 2022-ben kapott szakszerű felújítást, melynek tervezője Józsa Dávid építész volt. A maketthez az épület terveit a GySEV bocsátotta rendelkezésünkre.',
      'Az 1:87 léptékű állomásépület hossza a terepasztalon több, mint két méter.',
      'A makett vázát 2 mm vastag plexi lapok alkotják, ez jelenik meg az ablakokban üvegfelületként, erre került fel több rétegben kialakítva a külső falburkolat, melynek színét az eredeti kerámiaburkolathoz hasonlítva határoztuk meg. Az épület környezetének ábrázolása mellett törekedtünk a várócsarnok belső terében is a valóságos állapot minél hűbb leképezésére.',
      'A perontető alatt utasok sokasága várja az érkező vonatokat.',
    ],
  },
  {
    slug: 'soproni-deltavagany',
    pageTitle: 'Soproni deltavágány',
    heading: 'Sopron, deltavágány',
    lead: [
      'A deltavágány három különböző irányból érkező vasútvonal összekötésére szolgál. Sopronban az állomás keleti végén elágazó győri és a rendezőpályaudvarra vezető vonalakat kapcsolja össze a deltavágány.',
    ],
    body: [
      'A delta háromszögén vezet keresztül a Kőszegi úti aluljáró közúti és kerékpáros útvonala.',
      'A három modulból álló maketten a vágányok számát az érdekesebb játéklehetőség érdekében megnöveltük, a három vágányág közül kettőben létesítettünk dupla vágányt.',
      'A modulon ábrázoltuk az aluljárót a beton-, illetve gebionfalas támfalaival, a vasúti hidakat és a csatlakozó utakat.',
      'Az épületek közül kiemelendő a klubházunk, ahol a Soproni Vasútmodellezők és Vasútbarátok Egyesülete működik. Mellette a GySEV csonkavágányai láthatók.',
      'A vasút túloldalán egy ipari épületegyüttes áll, mellette a Rábatamási község keleti peremén található szennyvíztelep kicsinyített mása. A garázssor és a mögötte húzódó távhő-vezetékek szintén a soproni delta környezetében megtalálható motívumok.',
      'Az épületeket kartonból készítettük a növényzet részben gyári termék, részben a természetben gyűjtött növény-alapanyagra támaszkodva készült. A betonkerítések anyaga szintén karton, a drótkerítések szúnyoghálóból vannak. A csővezetékek elemei szívószálként kerültek kereskedelmi forgalomba.',
      'A modulokat gazdagító konténerek, ládák, hordók és zsákok szilikon formába öntött műgyantából készültek az Egyesület saját öntőműhelyében, akárcsak a garázsok pala- és a szennyvíztelep öltözőépületének cseréptetője. A szennyvíztelep szippantós IFA teherautójának felépítménye egy funkcióját vesztett kondenzátorra épül.',
    ],
    views: 1019,
  },
  {
    slug: 'varkerulet',
    pageTitle: 'Várkerület modul',
    heading: 'Sopron, Várkerület',
    lead: [
      'A soproni várkerület a római alapokon álló középkori városfal külső oldalára épült házak mentén alakult ki a XVIII-XIX. században. Az épületek többsége klasszicista vagy historizáló stílusú, de vannak a második világháborúban megsérült épületek helyén emelt modern házak is.',
    ],
    image: { src: 'images/mini-world/varkerulet/main.jpg', alt: 'A Várkerület modul', ratio: '3 / 2' },
    body: [
      'A modell a Várkerület Széchenyi tér és Mária-oszlop közötti szakaszát mutatja be. A méretek csökkentése érdekében néhány épületet kihagytunk, de az elkészült makettek mindegyike torzítás nélküli, 1:87 méretarányban készült. Igyekeztünk a házsor íves vonalvezetését is visszaadni a maketten.',
      'A házak között látható a nagyrondella, a hozzá csatlakozó városfallal, felette emelkedik a Szent György-templom 1882-ben épített tornya. A négy modulból álló házsor végén a Mária-oszlop adja a zárómotívumot.',
      'A házak előtti területen bemutattuk a villamos vonalát, amit összekombináltunk a legutóbbi felújítás során kialakított térburkolattal. A Várkerületen a XX. század elején közlekedett villamos, igaz, hogy nem a maketten jelzett helyen, hanem a külső házsor előtt. Az úttestet autóforgalom közlekedtetésére tettük alkalmassá.',
      'A kivilágított házakban és az utcán számos jelenetet alakítottunk ki: a Széchenyi téren lehetőség van a Hűség-zászló felvonására és az emlékmű megkoszorúzására, az Orsolya iskola emeleti tantermében oktatás folyik, az iskola előtt gyülekező gyermekcsoport éppen a vasútmodell-kiállításra indul, miközben az igazgató titkárnője kerékpáron távozik az épületből, a rondella előtt a rezesbanda játszik, a templomtoronyban építőmunkások dolgoznak, a Mária-oszlop mögötti házban engedély nélküli ablakcsere folyik, az egyik ház homlokzatát pedig éppen beállványozták, hogy a vakolat hibáit kijavítsák. Több épületnél megmodelleztük a belső tereket is, főleg a földszinti helyiségekben levő üzleteket mutatunk be. Legizgalmasabb az OTP-ház, melyben mintegy kéttucatnyi mini-babaszoba kapott helyet. Ezek egyikében a családtagok éppen a terepasztalukon játszanak.',
      'A makett elkészítéséhez az épületek tervrajzaira volt szükség. Ezek egy részét tervezőirodáktól, illetve a műemlékfelügyelőségtől kaptuk meg. Amelyik épülethez nem volt terv, azoknak a homlokzatát felmértük és részletesen lefényképeztük.',
      'Az épületmakettek olcsó, egyszerű anyagokból készültek: a falakat kartonból vágtuk ki, az ablakokat több rétegű papírszerkezetek alkotják. A homlokzati tagozatokat az eredetieknek megfelelő formában készítettük el. A tetőcserepek és palák legnagyobb részt rajzlapból készültek, csupán néhány épületen alkalmaztunk kereskedelmi forgalomból származó cserepet imitáló építőlemezt. A teraszok bútorzatát is drótdarabkákból és polisztirol darabkákból készítettük. A térburkolat kövezését heteken át karcoltuk a rajzlapba. A városkép gyors változását jelzi, hogy némelyik épület színezése a makett elkészítése óta már megváltozott.',
      'A Várkerület alatt hatvágányos árnyékpályaudvart alakítottunk ki, ahol lehetőség van hosszú szerelvények tárolására. A hat vágányból kettőnek a környezetét egy korszerű, föld alatti állomásként mutatjuk be, ahonnan lépcsőkön, lifteken és mozgólépcsőkön lehet a felszínre jutni.',
    ],
    views: 586,
  },
];

export function findModel(slug: string): ModelEntry | undefined {
  return MODELS.find(model => model.slug === slug);
}
