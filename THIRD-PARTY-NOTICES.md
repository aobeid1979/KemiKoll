# Third-party notices

KemiKoll includes the following material that was not created by this project.

## GHS hazard pictograms

- **Files:** `src/KemiKoll.Web/wwwroot/img/ghs/GHS01.svg` – `GHS09.svg`, and PNG copies for the PDF export
  in `src/KemiKoll.Infrastructure/Exports/Pictograms/GHS01.png` – `GHS09.png`
  (converted with `rsvg-convert -w 160 -h 160 -b white`)
- **What:** the nine official hazard pictograms of the UN Globally Harmonized System (GHS),
  as required on labels by the EU CLP Regulation (EC) No 1272/2008, Annex V.
- **Source:** Wikimedia Commons, [Category: GHS pictograms](https://commons.wikimedia.org/wiki/Category:GHS_pictograms)

| File | Pictogram | Original file on Wikimedia Commons |
|------|-----------|------------------------------------|
| GHS01.svg | Exploding bomb | [GHS-pictogram-explos.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-explos.svg) |
| GHS02.svg | Flame | [GHS-pictogram-flamme.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-flamme.svg) |
| GHS03.svg | Flame over circle | [GHS-pictogram-rondflam.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-rondflam.svg) |
| GHS04.svg | Gas cylinder | [GHS-pictogram-bottle.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-bottle.svg) |
| GHS05.svg | Corrosion | [GHS-pictogram-acid.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-acid.svg) |
| GHS06.svg | Skull and crossbones | [GHS-pictogram-skull.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-skull.svg) |
| GHS07.svg | Exclamation mark | [GHS-pictogram-exclam.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-exclam.svg) |
| GHS08.svg | Health hazard | [GHS-pictogram-silhouette.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-silhouette.svg) |
| GHS09.svg | Environment | [GHS-pictogram-pollu.svg](https://commons.wikimedia.org/wiki/File:GHS-pictogram-pollu.svg) |

The files are used unchanged, only renamed to their GHS code.
See each file page above for its licence terms.

## PdfPig

- **What:** library used to read the text of PDF files (NuGet package `PdfPig`).
- **Source:** https://github.com/UglyToad/PdfPig
- **License:** Apache License 2.0

## Open XML SDK

- **What:** library used to write Excel (.xlsx) files, the inventory export (NuGet package `DocumentFormat.OpenXml`).
- **Source:** https://github.com/dotnet/Open-XML-SDK
- **License:** MIT License, © Microsoft Corporation

## PDFsharp and MigraDoc

- **What:** libraries used to write PDF files, the printable inventory export (NuGet package `PDFsharp-MigraDoc`).
- **Source:** https://github.com/empira/PDFsharp
- **License:** MIT License, © empira Software GmbH

## Noto Sans (font)

- **What:** the font of the PDF export, built into `KemiKoll.Infrastructure` (`src/KemiKoll.Infrastructure/Exports/Fonts/`). Regular and Bold, version 2.015.
- **Source:** https://github.com/notofonts/latin-greek-cyrillic (files from the npm package `@expo-google-fonts/noto-sans` 0.4.2)
- **License:** SIL Open Font License 1.1, © 2022 The Noto Project Authors. The full license text is in `src/KemiKoll.Infrastructure/Exports/Fonts/OFL.txt`.
