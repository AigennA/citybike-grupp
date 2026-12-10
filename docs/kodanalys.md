# Kodanalys av CityBike.Core

## Före
Antal varningar: 18 unika (filen docs/analys-fore.txt har 37 rader med "warning", eftersom bygget skriver listan två gånger).

| Regel | Antal | Var |
|---|---|---|
| CA1822 | 5 | TripLogger (2), AgeValidator, PriceCalculator, EmailValidator |
| CA1307 | 4 | EmailValidator (3), ReceiptHelper |
| CA1305 | 2 | TripLogger |
| CS8602 | 1 | TripLogger |
| CS0219 | 1 | TripLogger |
| CA1031 | 1 | TripLogger |
| CA1051 | 1 | TripLogger |
| CA2201 | 1 | TripLogger |
| CA1062 | 1 | TripLogger |
| CA1847 | 1 | ReceiptHelper |

Alla sju regler som övningen nämner (CS0219, CS8602, CA1305, CA1031, CA2201, CA1822 och CA1051) finns i TripLogger.cs.

## Prioritering

### 1. CS8602
Regel-id: CS8602
Var: TripLogger.Describe, rad 10
Vad det betyder: Koden anropar Trim() på customerName, som kan vara null.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Det kraschar på riktigt med NullReferenceException om namnet saknas. CA1062 på samma rad försvinner med samma åtgärd.

### 2. CA2201
Regel-id: CA2201
Var: TripLogger.Fail, rad 29
Vad det betyder: Metoden kastar System.Exception, som är för allmän.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Den som anropar kan inte fånga just det här felet utan att också fånga alla andra fel.

### 3. CA1031
Regel-id: CA1031
Var: TripLogger.ParseSeconds, rad 21
Vad det betyder: catch (Exception) fångar alla undantag.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Den kan dölja riktiga fel. int.TryParse gör samma sak utan try och catch.

### 4. CA1305
Regel-id: CA1305
Var: TripLogger.Describe, rad 11 och TripLogger.ParseSeconds, rad 19
Vad det betyder: string.Format och int.Parse beror på datorns språkinställning.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Resultatet kan bli olika på olika servrar. CultureInfo.InvariantCulture gör det samma överallt.

### 5. CS0219
Regel-id: CS0219
Var: TripLogger.Describe, rad 9
Vad det betyder: Variabeln unused får ett värde men används aldrig.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Den bryter inget, men den är död kod och lätt att ta bort.

### 6. CA1051
Regel-id: CA1051
Var: TripLogger.LastMessage, rad 5
Vad det betyder: Ett publikt fält som vem som helst kan ändra.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Kod utanför klassen kan skriva över det senaste meddelandet. En egenskap med private set skyddar det.

### 7. CA1822
Regel-id: CA1822
Var: PriceCalculator.Calculate, AgeValidator.IsAdult, EmailValidator.IsValid, TripLogger.ParseSeconds och TripLogger.Fail
Vad det betyder: Metoden använder inga instansdata och kan vara static.
Beslut (åtgärda, planera eller undertrycka): undertrycka (severity suggestion i .editorconfig)
Skäl: Det är bara ett förslag om prestanda. Att göra metoderna static skulle bryta alla tester och klasser som skapar en instans, till exempel BookingService och TripService som tar emot en PriceCalculator.

### 8. CA1307
Regel-id: CA1307
Var: EmailValidator.IsValid (3 ställen) och ReceiptHelper.EmailLine
Vad det betyder: Contains och IndexOf borde ange StringComparison.
Beslut (åtgärda, planera eller undertrycka): planera
Skäl: Det bryter inget i dag, eftersom vi söker efter tecknen @ och punkt. Det är en tydlighetsfråga som vi kan ta när vi ändrar de klasserna nästa gång.

### 9. CA1847
Regel-id: CA1847
Var: ReceiptHelper.EmailLine, rad 83
Vad det betyder: Contains("@") med en sträng kan bytas mot Contains('@') med ett tecken.
Beslut (åtgärda, planera eller undertrycka): planera
Skäl: Det är bara lite snabbare. Inget går fel i dag.

De tre viktigaste: CS8602, CA2201 och CA1031. De kan ge krasch eller dölja fel på riktigt.

## Efter
Antal varningar: 5 unika (docs/analys-efter.txt). CS8602: 0.

Åtgärdade i TripLogger.cs, en commit per regel: CS0219, CS8602 (och CA1062 med samma ändring), CA1305 i string.Format, CA1031 (och CA1305 i int.Parse) med int.TryParse, CA2201 och CA1051. Det är åtta varningar.

Undertryckt: CA1822, fem varningar. Jag sänkte den till suggestion i .editorconfig. Regeln säger bara att metoden kan vara static. Det är ingen bugg, och en static-metod går inte att byta ut eller skicka in som beroende. PriceCalculator skickas till exempel in i BookingService och TripService, och testerna skapar en instans av klasserna. Att följa regeln skulle bryta testerna utan att göra koden säkrare.

Kvar, planerade: CA1307 (4) och CA1847 (1) i EmailValidator och ReceiptHelper.

## Kodtäckning
Före: CityBike.Core har 91,2 % line coverage och 94 % branch coverage (47 av 50). Lägst är TripLogger (61,5 %) och PriceCalculator (72,7 %).
Efter: CityBike.Core har 95,2 % line coverage och 100 % branch coverage (50 av 50). TripLogger har 100 %.

Jag skrev nya tester för TripLogger: Describe tar bort mellanslag och sparar LastMessage, och ParseSeconds ger rätt tal för giltig text och 0 för ogiltig text. Varje test har en Assert som prövar resultatet.

PriceCalculator ligger kvar på 72,7 %. De tre rader som räknas som otäckta är konstanterna UnlockFee, PricePerStartedMinute och MaxPrice. Inget test kan köra dem, och alla regler för priset har redan tester.

## Reflektion
Den viktigaste varningen var CS8602, eftersom Describe kraschade med NullReferenceException när namnet saknades. Det är ett riktigt fel som en kund kunde ha råkat ut för. Den minst användbara var CA1822. Den säger att metoderna kan vara static, men vi behöver instanser för att kunna skicka in klasserna som beroenden och testa dem. Täckningen sa mig att ParseSeconds aldrig kördes av något test. Den sa inte om testerna var bra: PriceCalculator har bara 72,7 % fast alla regler är testade, och ett test utan Assert hade också höjt siffran. Jag skulle vilja att analysen körs vid varje bygge och i CI vid varje pull request, så att nya varningar syns innan koden granskas.
