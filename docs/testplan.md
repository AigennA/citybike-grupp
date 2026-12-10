# Testplan: CityBike

## Syfte och omfattning
Testerna ska visa att backend för CityBike räknar rätt pris, bokar cyklar rätt och tar rätt betalt när en resa avslutas. Vi testar CityBike.Core (PriceCalculator, BookingService och modulen för att avsluta resor) och API:et i CityBike.Api.

Vi testar inte kundappen, adminpanelen, styrenheten och dess firmware, riktiga betalningar eller prestanda under hög belastning. De ligger utanför vår kod eller kräver en driftlik miljö.

## Risker
Sannolikhet (S) och konsekvens (K) från 1 till 3. Värde = S × K.

| Risk | S | K | Värde |
|---|---|---|---|
| Kunden får betala två gånger för samma resa (K2 i kvalitetsanalysen) | 2 | 3 | 6 |
| Priset blir fel vid gränserna för påbörjad minut eller taket på 250 kr (P1 till P3) | 2 | 2 | 4 |
| En kund kan se en annan kunds resa eller personuppgifter (K5, G3) | 2 | 3 | 6 |
| Personuppgifter hamnar i loggar eller testdata (G6) | 2 | 2 | 4 |

## Testnivåer och verktyg
- Enhet: xUnit för prisregler och validering, och Moq för att ersätta repository, betalning och klocka. Det är snabbt och visar exakt var felet sitter.
- Integration: WebApplicationFactory för att testa API:et i processen med en riktig HTTP-stack, och tester där riktiga klasser jobbar tillsammans utan mockar.
- System och acceptans: utanför omfattningen i det här projektet.

## Spårbarhet

## Miljö och data

## Roller och tidplan

## Regelverk

## Kriterier för klart
