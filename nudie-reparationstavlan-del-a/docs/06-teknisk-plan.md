# 06 Teknisk plan

## ER-diagram
```mermaid
erDiagram
  STATION ||--o{ USER : har
  STATION ||--o{ REPAIRJOB : ansvarar
  REPAIRJOB ||--o{ STATUSEVENT : historik
  REPAIRJOB ||--o| OFFER : kan_fa
  OFFER ||--o| DISCOUNTCODE : ger
  STATION { guid id string name string type bool active }
  USER { guid id string email string passwordHash string role guid stationId bool active }
  REPAIRJOB { guid id string code string tokenHash string customerName string customerEmail string damage string status date estimatedReady string dateReason int version datetime createdAt datetime closedAt }
  STATUSEVENT { guid id guid jobId string status datetime at guid userId }
  OFFER { guid id guid jobId string reason string answer datetime answeredAt }
  DISCOUNTCODE { guid id guid offerId string code date expires }
```

## Statusflöde
```mermaid
stateDiagram-v2
  [*] --> Inlamnad
  Inlamnad --> IKo
  IKo --> Lagas
  Lagas --> Klar
  Klar --> Hamtad
  Inlamnad --> ForSliten
  IKo --> ForSliten
  ForSliten --> Inlost: accepterat och bekräftat
  ForSliten --> Klar: avböjt
  Hamtad --> [*]
  Inlost --> [*]
```

## Arkitektur
```mermaid
flowchart LR
  A[React + TypeScript] -->|HTTPS/JSON| B[ASP.NET Core Web API]
  B --> C[(SQL-databas via EF Core)]
```

## API-endpoints
| Metod | Path | Vem | Story |
|---|---|---|---|
| POST | /api/auth/login | Alla | US-2.3 |
| GET | /api/public/jobs/{token} | Kund | US-1.2, US-1.3 |
| POST | /api/public/jobs/{token}/offer-answer | Kund | US-3.2 |
| GET | /api/jobs | Butik | US-2.1, US-2.4 |
| POST | /api/jobs | Butik | US-1.1 |
| GET | /api/jobs/{id} | Butik | US-2.2 |
| PATCH | /api/jobs/{id}/status | Butik | US-2.2 |
| PATCH | /api/jobs/{id}/estimate | Butik | US-1.4 |
| POST | /api/jobs/{id}/offer | Butik | US-3.1 |
| POST | /api/jobs/{id}/offer/confirm | Butik | US-3.3 |
| GET | /api/overview?from&to&type | HQ | US-4.1, US-4.2 |
| POST | /api/stations | HQ | US-4.3 |
| POST | /api/users | HQ | US-4.3 |
| PATCH | /api/users/{id} | HQ | US-4.3 |

## Behörighetsmatris
| Åtgärd | Kund (token) | Butik/partner | HQ |
|---|---|---|---|
| Se ett jobb | Eget, utan interna fält | Egen station | Nej |
| Skapa jobb, byta status, datum | Nej | Egen station | Nej |
| Skapa erbjudande, bekräfta inlämning | Nej | Egen station | Nej |
| Svara på erbjudande | Eget | Nej | Nej |
| Se rabattkod | Egen | Nej | Nej |
| Se översikt (bara siffror) | Nej | Nej | Ja |
| Hantera stationer och användare | Nej | Nej | Ja |

| Roll | Data som syns |
|---|---|
| Kund | Kod, status, historik, station, klartdatum, erbjudande, rabattkod |
| Butik/partner | Egna stationens jobb inklusive namn, e-post och skada |
| HQ | Aggregerade siffror, stationer, personalkonton |

## Säkerhet
Token: minst 128 bitar slump, bara hash sparas. Rate limiting på publika endpoints och inloggning. Station tas från inloggningen, aldrig från anropet. Versionsfält mot samtidiga ändringar.

## Mätvärden
| Mätvärde | Beräkning | Mål (antagande) |
|---|---|---|
| Andel jobb klara senast först lovade datum | klara i tid / alla klara | minst 85 % |
| Skillnad i väntetid mellan stationer | median dagar Inlämnad→Klar, högsta minus lägsta station | minskar över tid |
