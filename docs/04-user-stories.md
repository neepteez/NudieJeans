# 04 User stories

Use cases finns i [03-use-cases.md](03-use-cases.md). Kundens svar som styr storyerna finns i [02-kundfragor.md](02-kundfragor.md).

| Epic | Namn |
|---|---|
| E1 | Inlämning och status |
| E2 | Butikens kö |
| E3 | Utslitna par |
| E4 | Huvudkontorets översikt |

Statusar: Inlämnad → Under lagning → Klar att hämta → Hämtad, plus För sliten.

## Stories

### US-1.1 Registrera inlämning
Epic: E1 | Priority: Must | Size: M | Role: Butik | UC: UC-1

Som butikspersonal vill jag registrera en inlämning med "klar senast" så att paret hamnar i kön och kunden kan följa det.
- [ ] Givet att jag är inloggad, När jag sparar en komplett inlämning, Så skapas ett jobb med status Inlämnad på min station med ärendekod och kopplat till kundens e-post.
- [ ] Givet att e-post eller "klar senast" saknas, När jag sparar, Så markeras fältet och inget jobb skapas.
- [ ] Givet en ny kund, När jag sparar, Så visas en aktiveringskod som jag kan ge kunden.

### US-1.2 Följa status
Epic: E1 | Priority: Must | Size: M | Role: Kund | UC: UC-2

Som inloggad kund vill jag se status på mina jeans så att jag slipper ringa.
- [ ] Givet att jag är inloggad, När jag öppnar mina jobb, Så ser jag bara mina egna jobb med status, station och historik.
- [ ] Givet ett jobb som tillhör en annan kund, När jag öppnar det, Så visas "hittades inte" utan andra uppgifter.

### US-1.3 Se klar senast
Epic: E1 | Priority: Must | Size: S | Role: Kund | UC: UC-2

Som kund vill jag se när jeansen senast ska vara klara så att jag kan planera.
- [ ] Givet ett öppet jobb, När jag öppnar det, Så visas "klar senast".

### US-1.4 Ändra klar senast med orsak
Epic: E1 | Priority: Should | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag flytta "klar senast" så att kunden får rätt besked.
- [ ] Givet ett öppet jobb, När jag sparar nytt datum med orsak, Så ser kunden både datum och orsak.
- [ ] Givet att orsak saknas, När jag sparar, Så nekas ändringen.

### US-1.5 Logga in som kund och aktivera konto
Epic: E1 | Priority: Must | Size: M | Role: Kund | UC: UC-2

Som kund vill jag aktivera mitt konto med koden från butiken och logga in med e-post så att bara jag når mina jeans.
- [ ] Givet rätt e-post och aktiveringskod, När jag väljer lösenord, Så aktiveras kontot och jag kan logga in.
- [ ] Givet fel aktiveringskod, När jag försöker aktivera, Så nekas det och kontot förblir inaktiverat.
- [ ] Givet fel e-post eller lösenord, När jag loggar in, Så visas ett neutralt fel.

### US-2.1 Se stationens kö
Epic: E2 | Priority: Must | Size: M | Role: Butik | UC: UC-3

Som butikspersonal vill jag se min stations kö sorterad på "klar senast" så att jag tar rätt jobb först.
- [ ] Givet öppna jobb, När jag öppnar kön, Så visas bara min stations jobb, sorterade med äldst "klar senast" först.

### US-2.2 Byta status
Epic: E2 | Priority: Must | Size: M | Role: Butik | UC: UC-3

Som butikspersonal vill jag byta status så att kund och kontor ser läget.
- [ ] Givet ett jobb Inlämnad, När jag väljer Under lagning, Så sparas status och historik.
- [ ] Givet ett jobb som är Hämtad, När jag försöker ändra status, Så nekas det.
- [ ] Givet en otillåten övergång (till exempel Inlämnad direkt till Hämtad), När jag försöker, Så nekas det.

### US-2.3 Logga in som personal
Epic: E2 | Priority: Must | Size: M | Role: Butik | UC: UC-3

Som personal vill jag logga in så att bara behöriga når kunddata.
- [ ] Givet rätt uppgifter, När jag loggar in, Så kommer jag till vyn för min roll.
- [ ] Givet fel uppgifter, När jag loggar in, Så visas ett neutralt fel.

### US-2.4 Filtrera och söka i kön
Epic: E2 | Priority: Could | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag söka på kod så att jag hittar paret i disken.
- [ ] Givet ett jobb på min station, När jag söker på koden, Så visas jobbet.

### US-2.5 Se försenade ärenden
Epic: E2 | Priority: Should | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag se vilka jobb som är försenade så att jag kan agera innan kunden frågar.
- [ ] Givet ett öppet jobb där "klar senast" har passerat, När jag öppnar kön, Så är jobbet markerat som försenat.

### US-2.6 Se ej hämtade par
Epic: E2 | Priority: Could | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag se par som legat Klar att hämta i över 90 dagar så att jag kan följa upp dem.
- [ ] Givet ett jobb som varit Klar att hämta i mer än 90 dagar, När jag öppnar kön, Så är det markerat som ej hämtat.

### US-2.7 Kommentera ett jobb
Epic: E2 | Priority: Could | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag skriva en kommentar på ett jobb så att skadat eller försvunnet par dokumenteras.
- [ ] Givet ett jobb på min station, När jag sparar en kommentar, Så syns den i jobbets historik för stationen men inte för kunden.

### US-3.1 Markera par som för slitet
Epic: E3 | Priority: Must | Size: S | Role: Butik | UC: UC-4

Som butikspersonal vill jag markera ett par som för slitet så att kunden får ett erbjudande.
- [ ] Givet ett jobb Inlämnad, När jag markerar det För sliten med motivering, Så visas erbjudandet för kunden.

### US-3.2 Svara på erbjudande
Epic: E3 | Priority: Must | Size: M | Role: Kund | UC: UC-4

Som kund vill jag acceptera eller avböja så att jag bestämmer över mina jeans.
- [ ] Givet ett obesvarat erbjudande, När jag svarar, Så sparas svaret och butiken ser det. Avböjer jag blir status Klar att hämta.
- [ ] Givet ett besvarat erbjudande, När jag svarar igen, Så nekas det.

### US-3.3 Få rabattkod
Epic: E3 | Priority: Should | Size: S | Role: Kund | UC: UC-4

Som kund vill jag få en rabattkod så att inlämningen lönar sig.
- [ ] Givet att jag accepterat, När butiken bekräftar inlämningen, Så skapas en unik kod (20 %, engångs) giltig i 6 månader.

### US-4.1 Lagningar per station och månad
Epic: E4 | Priority: Must | Size: L | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag se antal lagningar och öppna jobb per station och månad så att jag ser var kön växer.
- [ ] Givet HQ-roll, När jag öppnar översikten, Så visas antal per station och månad utan kunduppgifter.

### US-4.2 Välja period och stationstyp
Epic: E4 | Priority: Should | Size: S | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag filtrera på period och på Egen eller Partner så att jag kan jämföra egna butiker mot partner.
- [ ] Givet en giltig period och en stationstyp, När jag filtrerar, Så räknas siffrorna om.
- [ ] Givet slutdatum före startdatum, När jag filtrerar, Så nekas valet.

### US-4.3 Hantera stationer och användare
Epic: E4 | Priority: Could | Size: M | Role: Huvudkontor | UC: UC-6

Som huvudkontor vill jag lägga till stationer och användare så att nya partner kommer igång.
- [ ] Givet en ny station med typ, När jag kopplar en användare, Så ser användaren bara den stationen.

### US-4.4 Flytta jobb mellan stationer
Epic: E4 | Priority: Won't | Size: L | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag flytta jobb så att köerna jämnas ut. Kunden har sagt att detta inte ingår i första versionen.
- [ ] Givet kundens godkännande, När jobbet flyttas, Så syns det i den nya stationens kö.

### US-4.5 Se andel för slitna par
Epic: E4 | Priority: Should | Size: S | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag se hur stor andel av jobben som blir För sliten så att jag ser hur mycket som inte går att laga.
- [ ] Givet HQ-roll och en period, När jag öppnar översikten, Så visas andel För sliten per station utan kunduppgifter.

### US-4.6 Anonymisera gamla personuppgifter
Epic: E4 | Priority: Could | Size: M | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag att personuppgifter tas bort ett år efter att ett ärende avslutats så att vi inte sparar mer än vi får.
- [ ] Givet ett avslutat ärende äldre än ett år, När rensningen körs, Så anonymiseras namn och e-post men jobbet finns kvar i statistiken.
- [ ] Givet ett aktivt ärende, När rensningen körs, Så ändras ingenting.

## Missbruksberättelser

### MB-1 Se andra kunders jobb
Epic: E1 | Priority: Must | Size: S | Role: Kund | UC: UC-2

Som inloggad kund vill jag byta id i anropet för att läsa andra kunders jobb.
- [ ] Givet ett jobb som tillhör en annan kund, När jag anropar det, Så svarar API:t 404 och inget visas.
- [ ] Givet många felaktiga inloggningsförsök på kort tid, När gränsen passeras, Så svarar API:t 429.

### MB-2 Nå en annan stations kö
Epic: E2 | Priority: Must | Size: S | Role: Butik | UC: UC-3

Som partneranvändare vill jag byta id i anropet för att se eller ändra en annan butiks jobb.
- [ ] Givet ett jobb på en annan station, När jag läser eller ändrar det, Så nekas det med 404 och inget ändras.

### MB-3 Läsa persondata som huvudkontor eller utloggad
Epic: E4 | Priority: Must | Size: S | Role: Huvudkontor | UC: UC-5

Som obehörig vill jag hämta kunduppgifter.
- [ ] Givet ingen inloggning, När ett personal-endpoint anropas, Så svarar API:t 401.
- [ ] Givet HQ-roll, När jobbdetaljer med persondata begärs, Så svarar API:t 403.

### MB-4 Skaffa extra rabattkoder
Epic: E3 | Priority: Must | Size: S | Role: Kund | UC: UC-4

Som kund vill jag upprepa anropet för att få flera koder.
- [ ] Givet att en kod finns för jobbet, När skapandet anropas igen, Så skapas ingen ny kod.
- [ ] Givet att anroparen är kund, När kod begärs före butikens bekräftelse, Så nekas det.

### MB-5 Ta över någon annans kundkonto
Epic: E1 | Priority: Must | Size: S | Role: Kund | UC: UC-2

Som illasinnad besökare vill jag registrera en annan persons e-post för att se hens jeans.
- [ ] Givet en e-post som inte aktiverats, När jag försöker aktivera utan rätt kod, Så nekas det och kontot förblir inaktiverat.
- [ ] Givet en aktiveringskod som redan använts, När den används igen, Så nekas det.
