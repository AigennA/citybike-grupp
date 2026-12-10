# Testplan: CityBike TripService

## Syfte och omfattning
Testerna ska visa att TripService avslutar en resa enligt reglerna T1 till T6: rätt resultat, rätt pris och rätt betalning. Vi testar TripService tillsammans med PriceCalculator och InMemoryTripRepository.

Vi testar inte riktiga betalningar, en riktig databas, API:et för resor, kundappen eller styrenheten. Vi rättar inte heller felen i TripService nu. Fynden rättas i lektion 7.

## Risker
Sannolikhet (S) och konsekvens (K) från 1 till 3. Värde = S × K.

| Risk | S | K | Värde |
|---|---|---|---|
| Kunden får betala två gånger för samma resa (T2, T4) | 2 | 3 | 6 |
| En misslyckad betalning låser resan, så att det inte går att ta betalt igen (T5) | 2 | 3 | 6 |
| Priset blir fel vid gränsen för en påbörjad minut eller vid taket på 250 kr (T3, P1 till P3) | 3 | 2 | 6 |
| En klocka som går fel ger negativ tid och kraschar avslutet (T6) | 2 | 2 | 4 |
| Kunden debiteras för en resa som inte finns (T1) | 1 | 3 | 3 |
| Personuppgifter hamnar i testdata eller loggar (G6) | 1 | 2 | 2 |

## Testnivåer och verktyg
- Enhet: xUnit och Moq. Repository, betalning och klocka är mockar, så att vi styr tiden och kan räkna anropen till Charge och Save. Det är snabbt och visar exakt vilken regel som bryts.
- Integration: xUnit med riktig PriceCalculator och InMemoryTripRepository, och två egna testklasser för klocka och betalning. Det visar att delarna fungerar tillsammans, till exempel att en resa går att betala igen efter ett misslyckande.
- WebApplicationFactory används bara för de befintliga API-testerna, eftersom TripService inte har något API än.

## Spårbarhet
| Regel | Testfall |
|---|---|
| T1 | EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge |
| T2 | EndTrip_AlreadyEndedTrip_ReturnsAlreadyEndedAndDoesNotCharge, EndTrip_AlreadyEndedTrip_DoesNotSave |
| T3 | EndTrip_Duration_ChargesExpectedPrice (0, 59, 60, 61, 1080, 5760 och 5761 sekunder), EndTrip_PartOfSecondIntoNewMinute_ChargesNextMinute |
| T4 | EndTrip_PaymentSucceeds_ReturnsCompleted, EndTrip_PaymentSucceeds_SavesEndTimeAndPrice, EndTrip_PaymentSucceeds_ChargesCustomerExactlyOnce |
| T5 | EndTrip_PaymentFails_ReturnsPaymentFailed, EndTrip_PaymentFails_DoesNotSaveTripAsEnded, EndTrip_PaymentFails_LeavesTripOpen, integrationstestet EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted |
| T6 | EndTrip_EndTimeBeforeStart_ReturnsInvalidTripAndDoesNotCharge (1 och 600 sekunder före start) |

## Miljö och data
Testerna körs lokalt med .NET 10 och `dotnet test tests/CityBike.Tests`. Alla måste vara gröna innan granskning. Testdata skapas i koden: resa 1, cykel 7, kund 42 och starttiden 2026-12-09 10:00 UTC. Vi använder inga namn, personnummer eller e-postadresser, och ingen riktig betaltjänst.

## Roller och tidplan
Jag gör projektet ensam och har därför alla roller, men delar arbetet i samma delar som en grupp:
- Del 1: T1 och T2
- Del 2: T3
- Del 3: T4 och T5
- Del 4: T6 och integrationstestet

Varje del får en egen gren och en egen pull request. Lektion 6: testplan och tester, och fynden skrivs i docs/fynd.md. Lektion 7: fynden rättas. Lektion 8: redovisning.

## Regelverk
| Regel | Tekniskt val | Bevis |
|---|---|---|
| GDPR art. 5.1 c, dataminimering (G6, R5) | Testdata har bara id-nummer. Inga personuppgifter i tester eller loggar. | Testfilerna och granskningen i pull requesten |
| CE: CityBike är tillverkare av styrenheten (C3, C4) | TripService ändrar inte firmware, så CE-provningen påverkas inte. Varje version av backend testas innan leverans. | Testkörningen med version och datum, sparad för varje leverans |
| Cyber Resilience Act: inga kända säkerhetshål vid leverans (CRA1) | Paketen har fasta versioner, och vi kör `dotnet list package --vulnerable` före leverans. | Utskriften från kommandot sparas med leveransen |
| Cyber Resilience Act: säkerhet från början (CRA4) | Varje ändring granskas i en pull request av en annan person. | Historiken med pull requests på GitHub |

## Kriterier för klart
- Varje regel T1 till T6 har minst ett test, och varje test har en Assert.
- Alla tester är gröna eller hoppade, och varje hoppat test pekar på ett fynd i docs/fynd.md.
- TripService.cs är inte ändrad av testerna.
- Granskaren har kontrollerat att testerna inte innehåller personuppgifter.
- Varje gren har slagits ihop via en granskad pull request.
