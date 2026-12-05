# 04 User stories

Use cases finns i [03-use-cases.md](03-use-cases.md).

| Epic | Namn |
|---|---|
| E1 | Inlämning och status |
| E2 | Butikens kö |
| E3 | Utslitna par |
| E4 | Huvudkontorets översikt |

## Stories

### US-1.1 Registrera inlämning
Epic: E1 | Priority: Must | Size: M | Role: Butik | UC: UC-1

Som butikspersonal vill jag registrera en inlämning så att paret hamnar i kön.
- [ ] Givet att jag är inloggad, När jag sparar en komplett inlämning, Så skapas ett jobb på min station med kod och statuslänk.
- [ ] Givet att e-post saknas, När jag sparar, Så markeras fältet och inget jobb skapas.

### US-1.2 Följa status
Epic: E1 | Priority: Must | Size: M | Role: Kund | UC: UC-2

Som kund vill jag se status via min länk så att jag slipper ringa.
- [ ] Givet en giltig länk, När jag öppnar den, Så ser jag status, station och historik.
- [ ] Givet en ogiltig länk, När jag öppnar den, Så visas "hittades inte" utan andra uppgifter.

### US-1.3 Se beräknat klartdatum
Epic: E1 | Priority: Must | Size: S | Role: Kund | UC: UC-2

Som kund vill jag se när jeansen beräknas vara klara så att jag kan planera.
- [ ] Givet ett öppet jobb, När jag öppnar statussidan, Så visas beräknat klartdatum.

### US-1.4 Ändra klartdatum med orsak
Epic: E1 | Priority: Should | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag flytta klartdatum så att kunden får rätt besked.
- [ ] Givet ett öppet jobb, När jag sparar nytt datum med orsak, Så ser kunden båda.
- [ ] Givet att orsak saknas, När jag sparar, Så nekas ändringen.

### US-2.1 Se stationens kö
Epic: E2 | Priority: Must | Size: M | Role: Butik | UC: UC-3

Som butikspersonal vill jag se min stations kö så att jag tar rätt jobb först.
- [ ] Givet öppna jobb, När jag öppnar kön, Så visas bara min stations jobb sorterade på klartdatum.

### US-2.2 Byta status
Epic: E2 | Priority: Must | Size: M | Role: Butik | UC: UC-3

Som butikspersonal vill jag byta status så att kund och kontor ser läget.
- [ ] Givet ett jobb I kö, När jag väljer Lagas, Så sparas status och historik.
- [ ] Givet ett Hämtat jobb, När jag försöker ändra status, Så nekas det.

### US-2.3 Logga in
Epic: E2 | Priority: Must | Size: M | Role: Butik | UC: UC-3

Som personal vill jag logga in så att bara behöriga når kunddata.
- [ ] Givet rätt uppgifter, När jag loggar in, Så kommer jag till vyn för min roll.
- [ ] Givet fel uppgifter, När jag loggar in, Så visas ett neutralt fel.

### US-2.4 Filtrera och söka i kön
Epic: E2 | Priority: Could | Size: S | Role: Butik | UC: UC-3

Som butikspersonal vill jag söka på kod så att jag hittar paret i disken.
- [ ] Givet ett jobb på min station, När jag söker på koden, Så visas jobbet.

### US-3.1 Markera par som för slitet
Epic: E3 | Priority: Must | Size: S | Role: Butik | UC: UC-4

Som butikspersonal vill jag markera ett par som för slitet så att kunden får ett erbjudande.
- [ ] Givet ett jobb I kö, När jag markerar det med motivering, Så visas erbjudandet för kunden.

### US-3.2 Svara på erbjudande
Epic: E3 | Priority: Must | Size: M | Role: Kund | UC: UC-4

Som kund vill jag acceptera eller avböja så att jag bestämmer över mina jeans.
- [ ] Givet ett obesvarat erbjudande, När jag svarar, Så sparas svaret och butiken ser det.
- [ ] Givet ett besvarat erbjudande, När jag svarar igen, Så nekas det.

### US-3.3 Få rabattkod
Epic: E3 | Priority: Should | Size: S | Role: Kund | UC: UC-4

Som kund vill jag få en rabattkod så att inlämningen lönar sig.
- [ ] Givet att jag accepterat, När butiken bekräftar inlämningen, Så skapas en unik kod giltig i 90 dagar.

### US-4.1 Översikt per station
Epic: E4 | Priority: Must | Size: L | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag se öppna och lagade jobb per station så att jag ser var kön växer.
- [ ] Givet HQ-roll, När jag öppnar översikten, Så visas antal per station utan kunduppgifter.

### US-4.2 Välja period och typ
Epic: E4 | Priority: Should | Size: S | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag filtrera på period och stationstyp så att jag kan jämföra.
- [ ] Givet en giltig period, När jag filtrerar, Så räknas siffrorna om.

### US-4.3 Hantera stationer och användare
Epic: E4 | Priority: Could | Size: M | Role: Huvudkontor | UC: UC-6

Som huvudkontor vill jag lägga till stationer och användare så att nya partner kommer igång.
- [ ] Givet en ny station, När jag kopplar en användare, Så ser användaren bara den stationen.

### US-4.4 Flytta jobb mellan stationer
Epic: E4 | Priority: Won't | Size: L | Role: Huvudkontor | UC: UC-5

Som huvudkontor vill jag flytta jobb så att köerna jämnas ut.
- [ ] Givet kundens godkännande, När jobbet flyttas, Så syns det i den nya stationens kö.

## Missbruksberättelser

### MB-1 Se andra kunders jobb
Epic: E1 | Priority: Must | Size: S | Role: Kund | UC: UC-2

Som illasinnad besökare vill jag gissa länkar för att läsa andras uppgifter.
- [ ] Givet en påhittad token, När den anropas, Så svarar API:t 404.
- [ ] Givet många försök på kort tid, När gränsen passeras, Så svarar API:t 429.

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
