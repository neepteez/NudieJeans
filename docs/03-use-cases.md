# 03 Use cases

```mermaid
flowchart LR
  K([Kund])
  B([Butik / partner])
  H([Huvudkontor])
  subgraph System[Reparationstavlan]
    UC1(UC-1 Registrera inlämning)
    UC2(UC-2 Följa status)
    UC3(UC-3 Hantera kön)
    UC4(UC-4 Erbjuda rabatt för utslitet par)
    UC5(UC-5 Se översikt per plats)
    UC6(UC-6 Hantera stationer och användare)
  end
  B --- UC1
  K --- UC2
  B --- UC3
  B --- UC4
  K --- UC4
  H --- UC5
  H --- UC6
```

## UC-1 Registrera inlämning
- **Aktör:** Butik/partner
- **Förvillkor:** Inloggad och kopplad till en station. Kunden är på plats.
- **Huvudflöde:** 1. Personalen väljer "Ny inlämning". 2. Fyller i kundens namn, e-post och skada. 3. Anger "klar senast" (systemet föreslår ett datum). 4. Personalen sparar. 5. Systemet visar ärendekoden och kopplar jobbet till kundens konto via e-posten. Är kunden ny skapas ett konto och en aktiveringskod visas, som personalen ger kunden.
- **Alternativa flöden:** 3a. Personalen ändrar det föreslagna datumet. 5a. Kunden har redan ett konto (samma e-post): jobbet kopplas dit, ingen ny aktiveringskod.
- **Felflöden:** 2a. Obligatoriskt fält saknas (inklusive "klar senast"): fältet markeras, inget sparas. 4a. Sparandet misslyckas: ifyllda uppgifter finns kvar och felet visas.

## UC-2 Följa status
- **Aktör:** Kund
- **Förvillkor:** Kunden har lämnat in jeans i en butik och har ett konto.
- **Huvudflöde:** 1. Kunden loggar in med e-post och lösenord. 2. Systemet visar kundens egna jobb. 3. Kunden öppnar ett jobb och ser status, station, "klar senast" och historik.
- **Alternativa flöden:** 1a. Första inloggningen: kunden anger e-post och aktiveringskod från butiken och väljer lösenord. 3a. Klar senast har flyttats: orsaken visas. 3b. Status är Klar att hämta: hämtningsinformation visas.
- **Felflöden:** 1b. Fel e-post eller lösenord: neutralt fel utan att säga vilket som var fel. 1c. För många försök: inloggningen spärras en stund (429). 1d. Fel aktiveringskod: nekas och kontot förblir inaktiverat. 3c. Jobb som tillhör någon annan: "hittades inte" (404). 3d. Tjänsten svarar inte: felmeddelande och "försök igen".

## UC-3 Hantera kön
- **Aktör:** Butik/partner
- **Förvillkor:** Inloggad.
- **Huvudflöde:** 1. Personalen öppnar kön. 2. Systemet visar stationens öppna jobb sorterade på "klar senast", äldst först. 3. Personalen väljer ett jobb. 4. Byter status (Inlämnad → Under lagning → Klar att hämta → Hämtad). 5. Historiken uppdateras.
- **Alternativa flöden:** 2a. Filtrerar på status eller söker på kod. 2b. Försenade jobb (klar senast passerat) markeras. 2c. Jobb som legat som Klar att hämta i över 90 dagar markeras som ej hämtade. 4a. Ändrar "klar senast" och anger orsak. 4d. Skriver en kommentar på jobbet, till exempel vid skadat eller försvunnet par, och kontaktar kunden utanför systemet.
- **Felflöden:** 4b. Otillåten statusövergång nekas. 4c. Någon annan har redan ändrat jobbet: systemet ber om omladdning. 3a. Jobb på annan station: "hittades inte" (404).

## UC-4 Erbjuda rabatt för utslitet par
- **Aktör:** Butik/partner och kund
- **Förvillkor:** Jobbet har status Inlämnad.
- **Huvudflöde:** 1. Butiken sätter status För sliten och motiverar. 2. Kunden loggar in och ser erbjudandet. 3. Kunden accepterar. 4. Butiken bekräftar att paret har lämnats in. 5. Systemet skapar en rabattkod (20 %, engångs, giltig 6 månader) som kunden ser. Ärendet avslutas.
- **Alternativa flöden:** 3a. Kunden tackar nej: status blir Klar att hämta (olagat) och kunden hämtar tillbaka paret.
- **Felflöden:** 3b. Erbjudandet är redan besvarat: nytt svar nekas. 5a. Koden kan inte skapas: inget ändras, butiken får försöka igen. 5b. Kunden försöker få kod före butikens bekräftelse: nekas.

## UC-5 Se översikt per plats
- **Aktör:** Huvudkontor
- **Förvillkor:** Inloggad med HQ-roll.
- **Huvudflöde:** 1. Öppnar översikten. 2. Ser antal lagningar per station och månad, öppna jobb, väntetid och andel för slitna. 3. Väljer period.
- **Alternativa flöden:** 3a. Filtrerar på egna butiker eller partner och jämför.
- **Felflöden:** 3b. Slutdatum före startdatum: valet nekas. 2a. Ingen data: tomt läge med förklaring. 2b. Försök att nå jobbdetaljer med persondata: nekas (403).

## UC-6 Hantera stationer och användare
- **Aktör:** Huvudkontor
- **Förvillkor:** Inloggad med HQ-roll.
- **Huvudflöde:** 1. Lägger till station med typ (Egen eller Partner). 2. Bjuder in användare och kopplar till stationen.
- **Alternativa flöden:** 2a. Inaktiverar en användare.
- **Felflöden:** 2b. E-posten finns redan: nekas. 1a. Station med öppna jobb kan inte inaktiveras.
