# 06 Teknisk plan

Planen följer kundens svar i [02-kundfragor.md](02-kundfragor.md).

## ER-diagram
```mermaid
erDiagram
  STATION ||--o{ USER : har_personal
  STATION ||--o{ REPAIRJOB : ansvarar
  USER ||--o{ REPAIRJOB : lamnar_in_som_kund
  REPAIRJOB ||--o{ STATUSEVENT : historik
  REPAIRJOB ||--o{ JOBCOMMENT : kommentarer
  REPAIRJOB ||--o| OFFER : kan_fa
  OFFER ||--o| DISCOUNTCODE : ger
  STATION { guid id string name string type bool active }
  USER { guid id string email string name string passwordHash string activationCodeHash datetime activationExpires string role guid stationId bool active datetime anonymizedAt }
  REPAIRJOB { guid id string code guid customerId guid stationId string damage string status date estimatedReady string dateReason int version datetime createdAt datetime closedAt }
  STATUSEVENT { guid id guid jobId string status datetime at guid userId }
  JOBCOMMENT { guid id guid jobId guid userId string text datetime at }
  OFFER { guid id guid jobId string reason string answer datetime answeredAt }
  DISCOUNTCODE { guid id guid offerId string code int percent date expires bool used }
```
Roller (USER.role): Customer, Store (butik och partner) och HQ. STATION.type är Egen eller Partner. Kunden har ingen station (stationId är tom). Namn och e-post ligger bara på USER, så anonymisering sker på ett ställe.

## Statusflöde
```mermaid
stateDiagram-v2
  [*] --> Inlamnad
  Inlamnad --> UnderLagning
  UnderLagning --> KlarAttHamta
  KlarAttHamta --> Hamtad
  Inlamnad --> ForSliten
  ForSliten --> KlarAttHamta: kund avböjer
  ForSliten --> [*]: kund accepterar och butiken bekräftar, rabattkod skapas
  Hamtad --> [*]
```
Försenat och ej hämtat är inga egna statusar utan beräknas: "försenat" när klar senast passerat och jobbet inte är Klar att hämta eller Hämtad, "ej hämtat" när jobbet varit Klar att hämta i över 90 dagar.

## Arkitektur
```mermaid
flowchart LR
  A[React (JavaScript, Vite)] -->|HTTPS/JSON| B[ASP.NET Core Web API]
  B --> C[(SQL-databas via EF Core)]
  B --> D[Bakgrundsjobb: anonymisering]
  D --> C
```

## API-endpoints
| Metod | Path | Vem | Story |
|---|---|---|---|
| POST | /api/auth/login | Alla | US-2.3, US-1.5 |
| POST | /api/auth/activate | Kund | US-1.5 |
| GET | /api/me/jobs | Kund | US-1.2 |
| GET | /api/me/jobs/{id} | Kund | US-1.2, US-1.3 |
| POST | /api/me/jobs/{id}/offer-answer | Kund | US-3.2 |
| GET | /api/jobs?status&q&overdue | Butik | US-2.1, US-2.4, US-2.5, US-2.6 |
| POST | /api/jobs | Butik | US-1.1 |
| GET | /api/jobs/{id} | Butik | US-2.2 |
| PATCH | /api/jobs/{id}/status | Butik | US-2.2 |
| PATCH | /api/jobs/{id}/estimate | Butik | US-1.4 |
| POST | /api/jobs/{id}/comments | Butik | US-2.7 |
| POST | /api/jobs/{id}/offer | Butik | US-3.1 |
| POST | /api/jobs/{id}/offer/confirm | Butik | US-3.3 |
| POST | /api/jobs/{id}/customer/activation-code | Butik | US-1.5 (tappad kod) |
| GET | /api/overview?from&to&type | HQ | US-4.1, US-4.2, US-4.5 |
| POST | /api/stations | HQ | US-4.3 |
| POST | /api/users | HQ | US-4.3 |
| PATCH | /api/users/{id} | HQ | US-4.3 |

Anonymisering (US-4.6) körs som bakgrundsjobb och har inget endpoint.

## Behörighetsmatris
| Åtgärd | Kund | Butik/partner | HQ |
|---|---|---|---|
| Se ett jobb | Eget, utan interna fält och kommentarer | Egen station | Nej |
| Skapa jobb, byta status, ändra klar senast | Nej | Egen station | Nej |
| Kommentera jobb | Nej | Egen station | Nej |
| Skapa erbjudande, bekräfta inlämning | Nej | Egen station | Nej |
| Ge kunden ny aktiveringskod (tappad kod) | Nej | Egen station | Nej |
| Svara på erbjudande | Eget | Nej | Nej |
| Se rabattkod | Egen | Nej | Nej |
| Se översikt (bara siffror) | Nej | Nej | Ja |
| Hantera stationer och användare | Nej | Nej | Ja |

| Roll | Data som syns |
|---|---|
| Kund | Egna jobb: kod, status, historik, station, klar senast, erbjudande, rabattkod |
| Butik/partner | Egna stationens jobb inklusive kundens namn, e-post, skada och kommentarer |
| HQ | Aggregerade siffror per station och månad, stationer, personalkonton. Aldrig kundnamn eller e-post |

## Personuppgifter
Namn och e-post sparas så länge ärendet är aktivt och ett år efter att det avslutats. Därefter anonymiserar ett bakgrundsjobb användaren (USER.anonymizedAt) medan jobbet finns kvar för statistiken.

## Säkerhet
- Lösenord och aktiveringskoder lagras bara som hash. Aktiveringskoden är engångs och har ett utgångsdatum.
- Rate limiting på inloggning och aktivering (429).
- Kundens id och stationens id tas från inloggningen, aldrig från anropet. Jobb som inte hör till anroparen ger 404.
- Versionsfält mot samtidiga ändringar.
- Personal-endpoints utan inloggning ger 401, fel roll ger 403.

## Mätvärden
| Mätvärde | Beräkning | Mål (antagande) |
|---|---|---|
| Andel jobb klara senast först lovade datum | klara i tid / alla klara | minst 85 % |
| Skillnad i väntetid mellan stationer | median dagar Inlämnad→Klar att hämta, högsta minus lägsta station | minskar över tid |

## Status efter Del B
Skillnader mellan planen ovan och det som är byggt:
- Frontend är skriven i JavaScript (React med Vite), inte TypeScript.
- Databasen är SQLite via EF Core.
- Butiken ser inte rabattkoden. Den visas bara för kunden, enligt matrisen. Butiken ser bara att koden är skapad.
- Butiken kan ge en kund som tappat sin aktiveringskod en ny kod (POST /api/jobs/{id}/customer/activation-code). Den gamla koden slutar gälla.
- Inte byggt: bakgrundsjobbet för anonymisering (US-4.6), PATCH /api/jobs/{id}/estimate (US-1.4), kommentarer (US-2.7), filter, sök och försenade i GET /api/jobs (US-2.4 till US-2.6) samt stationer och användare för HQ (US-4.3).

### Så räknar översikten
Siffrorna är per station och månad, efter månaden då jobbet lämnades in.
- Inlämningar: alla registrerade jobb.
- Lagningar: jobb som har haft status Under lagning, alltså där en lagning har påbörjats eller gjorts.
- Öppna jobb: jobb som inte är avslutade.
- Slitna par: jobb som fått ett erbjudande om för slitet par, oavsett om kunden tackade ja eller nej.
