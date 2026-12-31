# Reparationstavlan (case: Nudie Jeans)

Fiktivt skolcase. Inte beställt av eller kopplat till Nudie Jeans. Påhittade personer och uppgifter.

Systemet låter butiker registrera inlämnade jeans för reparation, kunden följa status och svara
på ett erbjudande när jeansen är för slitna, och huvudkontoret se siffror per station och månad.

## Länkar
- Driftsatt app: https://nudiejeans.onrender.com
- GitHub Project: https://github.com/users/neepteez/projects/4
- Klickbar prototyp (Del A): https://neepteez.github.io/NudieJeans/docs/05-design/prototyp/

Den gratis tjänsten somnar när ingen använder den, så första besöket kan ta upp till en minut.
Databasen (SQLite) nollställs vid omstart och fylls då med påhittad testdata.

## Testkonton (påhittade)
Alla har lösenordet `Test1234!`.

| Roll | E-post |
|---|---|
| Butik Göteborg | butik.goteborg@example.test |
| Butik Partner Malmö | butik.malmo@example.test |
| Kund | kund@example.test |
| Huvudkontor | hq@example.test |

Ny kund: logga in som butik, registrera en inlämning med en ny e-postadress och ge kunden
aktiveringskoden som visas. Kunden väljer sedan "Aktivera ditt konto" på inloggningssidan.

## Köra lokalt
Krav: .NET 10 SDK och Node.js 22.

1. Sätt hemligheten för tokens (sparas utanför repot, minst 32 slumpade tecken):
   `dotnet user-secrets set "Jwt:Key" "<slumpad text>" --project src/Reparationstavlan.Api`
2. Starta API:et: `dotnet run --project src/Reparationstavlan.Api` (port 5034)
3. Starta frontenden i en andra terminal: `cd frontend`, `npm install`, `npm run dev`
4. Öppna http://localhost:5173
5. Kör testerna: `dotnet test`

## Driftsättning
Frontenden och API:et byggs till en enda container med `Dockerfile` (React byggs med Vite och
serveras av .NET-API:et från samma adress). Tjänsten körs på Render. Hemligheten för tokens sätts
som miljövariabeln `Jwt__Key` på hosten och finns aldrig i repot.

## Vad som är byggt (alla Must-stories)
- Inloggning med JWT och tre roller (kund, butik, huvudkontor)
- Kund: aktivera konto, se egna jobb med status, klar senast och historik, svara på erbjudande, se rabattkod
- Butik: registrera inlämning, stationens kö, byta status, markera för sliten, bekräfta (rabattkoden skapas och visas bara för kunden), ge kunden ny aktiveringskod om den tappats
- Huvudkontor: översikt per station och månad (inlämningar, lagningar, öppna jobb och slitna par) med filter, utan kunduppgifter
- Missbruksberättelser: neutrala inloggningsfel, spärr mot gissning (429), engångsaktiveringskod,
  andras jobb ger 404, annan stations jobb ger 404, huvudkontoret nekas persondata (403),
  en rabattkod per jobb

## Inte byggt (Should/Could)
US-1.4 ändra klartdatum med orsak, US-2.4 filtrera och söka i kön, US-2.5 egen vy för försenade
ärenden (försenade jobb markeras dock i kön), US-2.6 ej hämtade par, US-2.7 kommentera ett jobb
samt övriga Should/Could för huvudkontoret.

## Tester och CI
Enhetstester och integrationstester (WebApplicationFactory) bevisar acceptanskriterierna,
även det som ska nekas. GitHub Actions bygger och testar API:et och bygger frontenden på varje PR.

## Säkerhet och val
- Id och station läses ur token på servern, aldrig ur anropet
- Inga hemligheter i repot: tokennyckeln sätts med user-secrets lokalt och miljövariabel vid drift
- Lösenord och koder sparas som hashar
- Rabattkoden visas bara för kunden, aldrig för butiken eller huvudkontoret
- Begränsningar: SQLite i containern nollställs vid omstart, och spärren mot gissning räknas per adress

## Dokument (Del A)
- [01 Företaget](docs/01-foretaget.md)
- [02 Kundfrågor](docs/02-kundfragor.md)
- [03 Use cases](docs/03-use-cases.md)
- [04 User stories](docs/04-user-stories.md)
- [05 Design](docs/05-design/README.md)
- [06 Teknisk plan](docs/06-teknisk-plan.md)
- [AI-logg](docs/ai-logg.md)
- [Skärmdumpar av projektvyer](docs/board/README.md)