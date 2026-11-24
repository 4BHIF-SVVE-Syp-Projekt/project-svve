# SVVE – Nachbau von svve.info (Angular + Bootstrap)

## Starten
```bash
npm install
npm start          # http://localhost:4200
npm run build      # Produktions-Build nach dist/
```

## Struktur
- `src/app/layout/` – Header (Navigation mit Dropdown „A mi mini világunk“) und Footer
- `src/app/pages/` – eine Komponente pro Seitentyp (Startseite, Rólunk, Modellseite, Műszaki jellemzők, Galéria, Album)
- `src/app/data/` – Inhalte: `navigation.ts` (Menü), `models.ts` (Texte der Modellseiten), `gallery.ts` (Alben)
- `src/app/shared/image-slot/` – Bild mit automatischem Platzhalter, solange die Datei fehlt
- `public/images/` – hier kommen die Bilder rein, siehe `public/images/README.md`
- `public/documents/` – Alapszabály-PDF

## Routen (gleich wie auf svve.info)
`/`, `/rolunk`, `/cseszneki-varrom`, `/holdraszallas`, `/parasztudvar`, `/rabatamasi-vasutallomas`,
`/sopron-allomas-felveteli-epulete`, `/soproni-deltavagany`, `/varkerulet`, `/moduljaink-muszaki-jellemzoi`,
`/galeria`, `/galeria/<album>`

Eine neue Modellseite = ein neuer Eintrag in `models.ts` + Menüpunkt in `navigation.ts`.
