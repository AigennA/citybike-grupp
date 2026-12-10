# Fynd

## F1: Sekundbråk räknas inte som en påbörjad minut
Regel: T3
Hittat av: Del 2 (T3), testet EndTrip_PartOfSecondIntoNewMinute_ChargesNextMinute
Allvar: Medel. Kunden får för lågt pris, till exempel 12,50 kr i stället för 15 kr efter 60,5 sekunder, och 10 kr i stället för 12,50 kr efter 0,5 sekunder. CityBike förlorar pengar på varje resa som slutar strax efter en hel minut.
Status: öppen
