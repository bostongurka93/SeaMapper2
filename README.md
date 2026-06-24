# SeaMapper2

SeaMapper2 är en modernisering av ett tidigt sjökortsprogram, ursprungligen utvecklat av min farsa i Visual Basic 5. Projektet använder C# och Avalonia UI för att skapa ett plattformsoberoende gränssnitt för att importera och hantera sjökort (**OBS!** Endast programmets egna .smd format).

![SeaMapper2](pictures/NewSeaMapper.png)

## Ursprung

Från början var SeaMapper ett program som skrevs av min farsa runt 2000/2001 i Visual Basic 5. Det går fortfarande att köra om man har tillgång till rätt dependencies. Programmet var tänkt att användas på samma sätt som plotters används idag, det gick att skanna in sina fysiska sjökort och använda i programmet (Om man hade Microsoft Access 97 och visste hur filerna var uppbyggda). Tanken var att programmet skulle köras på en laptop kopplad till en Garmin GPS 12 och användas som en plotter, men detta gjordes aldrig då kabeln för att göra detta var otroligt dyr. När jag efter att fått höra om detta program i många år tillslut fick tag på en ursprunglig installations-CD och installerade programmet väcktes idén att jag borde skriva om programmet i något modernare språk och ramverk. Då började ett projekt med att förstå programmet, efter en tid spenderat i ghidra och VB Decompiler, fick jag tillslut en uppfattning om programmets uppbyggnad. Jag började skriva ett modernare program i C# och WPF, men kände snabbt att om jag ska modernisera detta program så behöver jag använda ett modernt ramverk och bytte snabbt till Avalonia UI. Och därifrån har det sedan gått, förhoppningsvis har jag hållit mig hyfsat till MVVM mönstret, däremot finns det spår från att det varit en WPF app från början kvar än idag.

Orginalet:
![SeaMapper](pictures/OldSeaMapper.png)

## Funktioner

*   **Kartimport:** Stöd för PNG, JPEG, GIF, BMP och WebP.
*   **Koordinatval:** Användarvänligt gränssnitt för att välja koordinater på kartan.
*   **Ruttritning:** Möjlighet att rita rutter på sjökortet.
*   **.smd Filformat:** Lagrar kartinformation i ett zip-arkiv.
*   **.smr Filformat:** Lagrar ruttinformation i ett binärt format.
*   **Plattformsoberoende:** Körs på Windows, macOS och Linux. (För närvarande finns bara installationer för macOS och debian baserde linux distributioner)
*   **Flerspråkigt:** För närvarande finns programmet på svenska och engelska
*   **Themes:** För närvarande finns två themes, mörkt och ljust

## Filformat

*   **.smd:** Ett zip-arkiv som innehåller en XML-fil med kartdata och bilder.
*   **.smr:** En binär fil som innehåller information om rutter.
*   **.txt:** Som orginal programmet går rutter att spara som .txt-filer med koordinater för varje punkt.


## Systemkrav & Utveckling

För att köra eller bygga projektet från källkod behöver du:

* **Framework:** .NET 10.0
* **UI-Ramverk:** Avalonia UI 12.0
* **Mönster & Arkitektur:** CommunityToolkit.Mvvm (MVVM) samt Microsofts Dependency Injection (IoC/DI)

### Kompilering

Du kan enkelt kompilera och köra projektet via terminalen. Ställ dig i projektmappen och kör:

```bash
# Återställ dependencies och bygg projektet
dotnet build

# Kör applikationen
dotnet run SeaMapper2
```