# Fynd

## F1: Sekundbråk räknas inte som en påbörjad minut
Regel: T3
Hittat av: Del 2 (T3), testet EndTrip_PartOfSecondIntoNewMinute_ChargesNextMinute
Allvar: Medel. Kunden får för lågt pris, till exempel 12,50 kr i stället för 15 kr efter 60,5 sekunder, och 10 kr i stället för 12,50 kr efter 0,5 sekunder. CityBike förlorar pengar på varje resa som slutar strax efter en hel minut.
Status: Rättad. TripService avrundar nu tiden uppåt till hela sekunder med Math.Ceiling innan priset räknas (PR #10).

## F2: Misslyckad betalning sparar resan som avslutad
Regel: T5
Hittat av: Del 3 (T4 och T5), testerna EndTrip_PaymentFails_DoesNotSaveTripAsEnded och EndTrip_PaymentFails_LeavesTripOpen
Allvar: Hög. Resultatet blir PaymentFailed, men resan sparas ändå med sluttid och pris. Nästa försök att avsluta resan ger AlreadyEnded, så det går inte att ta betalt igen och CityBike får inga pengar för resan.
Status: Rättad. TripService tar betalt först och sparar resan som avslutad bara om betalningen lyckas (PR #11).

## F3: Sluttid före starttiden kraschar i stället för att ge InvalidTrip
Regel: T6
Hittat av: Del 4 (T6 och integrationstestet), testet EndTrip_EndTimeBeforeStart_ReturnsInvalidTripAndDoesNotCharge. Integrationstestet EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted bekräftar dessutom F2 med riktiga klasser: andra försöket gav AlreadyEnded i stället för Completed.
Allvar: Medel. Om klockan går fel kastar EndTrip ArgumentOutOfRangeException ("Tiden får inte vara negativ") i stället för att returnera InvalidTrip. Ingen betalning görs, men den som anropar får ett undantag den inte väntar sig, och resan går inte att avsluta.
Status: Rättad. TripService returnerar InvalidTrip när sluttiden är före starttiden, innan priset räknas (PR #12).
