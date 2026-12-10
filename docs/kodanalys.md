# Kodanalys av CityBike

Analysen körs med `src/Directory.Build.props` (AnalysisMode All) på hela src, genom att bygga CityBike.Api, som också bygger CityBike.Core. CA1822 är redan sänkt till suggestion i `.editorconfig` sedan lektion 6.

## Före
Antal varningar: 10 unika (docs/analys-fore.txt har 21 rader med "warning", eftersom bygget skriver listan två gånger).

| Regel | Antal | Var |
|---|---|---|
| CA1307 | 4 | EmailValidator.cs rad 7, 12 och 20, ReceiptHelper.cs rad 83 |
| CA1062 | 2 | InMemoryTripRepository.cs rad 9 och 19 |
| CA1515 | 2 | InMemoryBikeRepository.cs rad 5, Program.cs rad 42 |
| CA1847 | 1 | ReceiptHelper.cs rad 83 |
| CA1861 | 1 | Program.cs rad 37 |

## Åtgärdade

## Undertryckta eller planerade

## Efter
Antal varningar: 

## Beroenden
Resultat av dotnet list package --vulnerable: inga sårbara paket i CityBike.Core, CityBike.Api, CityBike.Tests eller CityBike.Api.Tests (kört 2026-12-10).
