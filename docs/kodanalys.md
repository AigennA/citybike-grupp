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
Varje regel åtgärdades i en egen pull request (#14 till #18).

Regel-id: CA1062
Var: InMemoryTripRepository.cs, Add och Save
Vad som ändrades: ArgumentNullException.ThrowIfNull(trip) först i båda metoderna. Nya tester i InMemoryTripRepositoryTests.cs visar det nya beteendet. (PR #14)

Regel-id: CA1307
Var: EmailValidator.cs rad 7, 12 och 20
Vad som ändrades: Contains och IndexOf anger StringComparison.Ordinal. Beteendet är detsamma. (PR #15)

Regel-id: CA1847 och CA1307
Var: ReceiptHelper.cs rad 83
Vad som ändrades: Contains("@") blev Contains('@', StringComparison.Ordinal). (PR #16)

Regel-id: CA1861
Var: Program.cs rad 37
Vad som ändrades: Listan med testkunder ligger i ett private static readonly-fält i Program i stället för att skapas vid varje anrop. (PR #17)

Regel-id: CA1515
Var: InMemoryBikeRepository.cs rad 5
Vad som ändrades: Klassen är nu internal sealed, eftersom den bara används i Program.cs. (PR #18)

## Undertryckta eller planerade
Regel-id: CA1515
Var: Program.cs, klassen Program
Skäl: Program måste vara public för att integrationstesterna ska kunna använda WebApplicationFactory<Program>. Undertryckt med SuppressMessage och Justification på klassen. (PR #18)

Regel-id: CA1812
Var: InMemoryBikeRepository.cs
Skäl: Varningen kom när klassen blev internal. Analysen ser inte att DI-containern skapar klassen via AddSingleton i Program.cs, så det är ett falskt larm. Undertryckt med SuppressMessage och Justification på klassen. (PR #18)

Regel-id: CA1822
Var: bland annat PriceCalculator, AgeValidator och EmailValidator
Skäl: Sänkt till suggestion i .editorconfig sedan lektion 6. Metoderna kan vara static, men klasserna skickas in som beroenden och testerna skapar instanser av dem.

## Efter
Antal varningar: 0 (docs/analys-efter.txt: 0 Warning(s), 0 Error(s)). Före: 10. Alla åtgärdade eller undertryckta med skäl.

## Beroenden
Resultat av dotnet list package --vulnerable: inga sårbara paket i CityBike.Core, CityBike.Api, CityBike.Tests eller CityBike.Api.Tests (kört 2026-12-10).
