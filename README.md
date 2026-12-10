# CityBike

Projektarbete i kursen Test, verifiering och certifiering. CityBike är en tjänst för att hyra elcyklar. Repot innehåller backend för prisberäkning, bokning och avslut av resor, med enhetstester och integrationstester. I projektet testar vi modulen TripService.

## Krav
- .NET 10 SDK (kontrollera med `dotnet --version`)
- Git

## Struktur
- `src/CityBike.Core`: affärslogik, till exempel PriceCalculator, BookingService och TripService
- `src/CityBike.Api`: webb-API (ASP.NET Core minimal API)
- `tests/CityBike.Tests`: enhetstester med xUnit och Moq
- `tests/CityBike.Api.Tests`: integrationstester med WebApplicationFactory
- `docs`: teamregler, testplan, fynd och övrig dokumentation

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

## Arbetssätt
Se `docs/teamregler.md`. Ingen pushar direkt till main, och varje pull request granskas av en annan person.
