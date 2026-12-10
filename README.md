# CityBike

Projektarbete i kursen Test, verifiering och certifiering. CityBike är en tjänst för att hyra elcyklar. Repot innehåller backend för prisberäkning, bokning och avslut av resor, med enhetstester och integrationstester. I projektet testar vi modulen TripService.

Versionen som ska bedömas har taggen `redovisning`.

## Krav
- .NET 10 SDK (kontrollera med `dotnet --version`)
- Git

## Hämta koden
```
git clone https://github.com/AigennA/citybike-grupp.git
cd citybike-grupp
git switch --detach redovisning
```

## Struktur
- `src/CityBike.Core`: affärslogik, till exempel PriceCalculator, BookingService och TripService (i mappen `Trips`)
- `src/CityBike.Api`: webb-API (ASP.NET Core minimal API)
- `tests/CityBike.Tests`: enhetstester med xUnit och Moq, och integrationstester för TripService med riktiga klasser
- `tests/CityBike.Api.Tests`: integrationstester mot API:et med WebApplicationFactory
- `docs`: testplan, fynd, kodanalys, teamregler och dokumentation från tidigare lektioner

## Kör backend
```
dotnet run --project src/CityBike.Api
```
API:et svarar på http://localhost:5167, till exempel http://localhost:5167/api/price?seconds=1080.

## Kör testerna
```
dotnet test tests/CityBike.Tests
dotnet test tests/CityBike.Api.Tests
```

Bara testerna för TripService:
```
dotnet test tests/CityBike.Tests --filter "FullyQualifiedName~TripService"
```

## Kör kodanalysen
Analysen är påslagen för alla projekt under `src` med `src/Directory.Build.props`. Varningarna syns när du bygger:
```
dotnet build src/CityBike.Api --no-incremental
```
Resultatet finns i `docs/kodanalys.md`.

## Dokumentation
- `docs/testplan.md`: testplan med risker, testnivåer, spårbarhet, regelverk och resultat
- `docs/fynd.md`: felen som testerna hittade i TripService och hur de rättades
- `docs/kodanalys.md`: statisk kodanalys före och efter, och kontroll av beroenden

## Arbetssätt
Se `docs/teamregler.md`. Ingen pushar direkt till main, och varje ändring går via en pull request som granskas.
