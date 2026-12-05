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
- **Huvudflöde:** 1. Personalen väljer "Ny inlämning". 2. Fyller i namn, e-post och skada. 3. Systemet föreslår klartdatum. 4. Personalen sparar. 5. Systemet visar kod och statuslänk.
- **Alternativa flöden:** 3a. Personalen ändrar datumet. 
- **Felflöden:** 2a. Obligatoriskt fält saknas: fältet markeras, inget sparas. 4a. Sparandet misslyckas: ifyllda uppgifter finns kvar och felet visas.

## UC-2 Följa status
- **Aktör:** Kund
- **Förvillkor:** Kunden har sin statuslänk.
- **Huvudflöde:** 1. Kunden öppnar länken. 2. Systemet visar status, station, klartdatum och historik.
- **Alternativa flöden:** 2a. Klart datum har flyttats: orsaken visas. 2b. Status är Klar: hämtningsinformation visas.
- **Felflöden:** 1a. Ogiltig länk: neutralt "hittades inte". 2c. Tjänsten svarar inte: felmeddelande och "försök igen".

## UC-3 Hantera kön
- **Aktör:** Butik/partner
- **Förvillkor:** Inloggad.
- **Huvudflöde:** 1. Personalen öppnar kön. 2. Systemet visar stationens jobb, äldst klartdatum först. 3. Personalen väljer ett jobb. 4. Byter status. 5. Historiken uppdateras.
- **Alternativa flöden:** 4a. Ändrar klartdatum och anger orsak. 2a. Filtrerar på status.
- **Felflöden:** 4b. Otillåten övergång nekas. 4c. Någon annan har redan ändrat jobbet: systemet ber om omladdning.

## UC-4 Erbjuda rabatt för utslitet par
- **Aktör:** Butik/partner och kund
- **Förvillkor:** Jobbet är Inlämnat eller I kö.
- **Huvudflöde:** 1. Butiken markerar För sliten och motiverar. 2. Kunden ser erbjudandet på statussidan. 3. Kunden accepterar. 4. Butiken bekräftar att paret behålls. 5. Systemet skapar en rabattkod som kunden ser.
- **Alternativa flöden:** 3a. Kunden tackar nej: status blir Klar för hämtning (olagad).
- **Felflöden:** 3b. Erbjudandet är redan besvarat: nytt svar nekas. 5a. Koden kan inte skapas: inget ändras, butiken får försöka igen.

## UC-5 Se översikt per plats
- **Aktör:** Huvudkontor
- **Förvillkor:** Inloggad med HQ-roll.
- **Huvudflöde:** 1. Öppnar översikten. 2. Ser öppna jobb, lagade par och väntetid per station. 3. Väljer period.
- **Alternativa flöden:** 3a. Filtrerar på egna butiker eller partner.
- **Felflöden:** 3b. Slutdatum före startdatum: valet nekas. 2a. Ingen data: tomt läge med förklaring.

## UC-6 Hantera stationer och användare
- **Aktör:** Huvudkontor
- **Förvillkor:** Inloggad med HQ-roll.
- **Huvudflöde:** 1. Lägger till station. 2. Bjuder in användare och kopplar till stationen.
- **Alternativa flöden:** 2a. Inaktiverar en användare.
- **Felflöden:** 2b. E-posten finns redan: nekas. 1a. Station med öppna jobb kan inte inaktiveras.
