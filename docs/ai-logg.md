# AI-logg

Verktyg: Claude (Anthropic).

## Sammanfattning
Jag arbetar ensam med uppgiften och har använt AI som bollplank och teknisk hjälp, eftersom
projektet är stort. Analysen av företaget (01) och mina kundfrågor (02) är helt mina egna, utan AI.
I övriga delar har AI hjälpt mig i olika grad, vilket framgår nedan. Jag har gått igenom allt
material och kan förklara det jag lämnar in.

## Del A

### 01 Företaget
- **AI:** Ingen AI.
- **Jag:** Researchade via Google och skrev allt med egna ord.

### 02 Kundfrågor
- **AI:** Ingen AI.
- **Jag:** Frågorna bygger på min egen erfarenhet från att ha jobbat i butik.

### 03 Use cases
- **AI:** Jag diskuterade mina idéer med AI, som resonerade kring dem.
- **Jag:** Idéerna kom från mig. Jag valde vad som skulle vara med.

### 04 User stories
- **AI:** Jag kom med många idéer. Jag bad sedan AI sammanfatta dem och formulera dem tekniskt:
  user stories, acceptanskriterier och missbruksberättelser.
- **Jag:** Innehållet utgår från mina idéer. Jag granskade resultatet och satte prioritet (MoSCoW) och storlek.

### 05 Design och prototyp
- **AI:** Jag beskrev exakt vilken design jag ville ha, och AI byggde den tekniskt (prototypen).
- **Jag:** Designen och flödena är mina beslut. Jag testade prototypen.

### 06 Teknisk plan
- **AI:** Jag bollade med AI, som tog fram ett färdigt förslag: domänmodell, endpoints,
  behörighetsmatris och säkerhetsresonemang.
- **Jag:** Jag granskade förslaget och anpassade det efter scope och kundsvaren.

### GitHub Project
- **AI:** AI hjälpte mig med innehållet, bland annat issue-texterna (user stories och acceptanskriterier).
- **Jag:** Jag skapade projektet, la in issues, satte Priority, Size, Role och Iteration,
  kopplade stories till epics och byggde vyerna.

## Del B

### API och databas
- **AI:** AI skrev kodutkast och tester utifrån min tekniska plan och mina user stories.
- **Jag:** Jag körde, felsökte och rättade fel, bestämde ordning och scope (bara Must),
  arbetade med issues, branches och PR:er och kan förklara flödena.

### Frontend
- **AI:** AI skrev React-koden utifrån mina vyer och mitt API.
- **Jag:** Jag provkörde alla roller, rapporterade fel och godkände resultatet.

### Driftsättning
- **AI:** AI föreslog Docker och Render.
- **Jag:** Jag skapade tjänsten, satte hemligheten och verifierade den publika adressen.

### Säkerhet
- **AI:** AI påpekade en säkerhetsvarning i ett paket och att databasfilen låg i repot.
- **Jag:** Jag uppdaterade paketet, tog bort filen ur git och lade till `*.db` i `.gitignore`.