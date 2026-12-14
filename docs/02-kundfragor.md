# 02 Kundfrågor

Mina tio frågor ställdes 5 dec. Billie (kunden) svarade 7 dec, efter att Del A först lämnats in. Det första utkastet byggde därför på egna antaganden. Den här filen och resten av docs är uppdaterade efter Billies svar.

| # | Fråga | Kundens svar (Billie, 7 dec) | Vad svaret ändrade i lösningen |
|---|---|---|---|
| 1 | Hur lämnas jeansen in, och krävs konto? | I butik i första versionen. Kunden loggar in med e-post för att följa sina jeans. | Tokenlänk utan konto togs bort. Kund blir en roll med inloggning (e-post + lösenord). Butiken registrerar kunden vid inlämning och kunden aktiverar kontot med en engångskod (se 06). Kundens endpoints ligger under `/api/me`. |
| 2 | Vilka statusar finns och vem ändrar dem? | Inlämnad → Under lagning → Klar att hämta → Hämtad, plus För sliten. Butikens personal ändrar status. | Statuslistan ändrad (steget "I kö" borttaget, nya namn). Bara butik/partner ändrar status, aldrig kund eller huvudkontor. Statusflödet i 06 är omritat. |
| 3 | Klartdatum, aviseringar, försening? | Butiken lovar "klar senast" vid inlämning. Försenade ärenden ska synas för butiken. Notiser är bra att ha. | Klartdatum är obligatoriskt vid inlämning (US-1.1). Ny story US-2.5 visar försenade ärenden. Notiser är utanför första versionen. |
| 4 | Vem avgör att paret är för slitet? | Personalen. Kunden kan tacka nej och få tillbaka jeansen, eller lämna in dem mot rabattkod. | Behåller erbjudandeflödet (UC-4, US-3.1–3.3). Kundens val (acceptera/avböja) görs i kundens inloggade vy. |
| 5 | Hur fungerar rabattkoden? | En textkod, 20 %, giltig 6 månader, engångsbruk. "Bör ha", inte måste. | Giltighet ändrad från 90 dagar till 6 månader i ER, user stories och prototyp. US-3.3 är Should. Ingen inlösen i systemet (utanför scope). |
| 6 | Får jobb flyttas mellan butiker? | Inte i första versionen. | US-4.4 förblir Won't. |
| 7 | Har partner samma rättigheter? | Partnerstationer är butiker med typen Partner, samma funktioner, ser bara sina egna ordrar. | Ingen egen roll för partner. Station har typ (Egen/Partner) och all behörighet styrs av stationId från inloggningen. |
| 8 | Vilka personuppgifter, och hur länge? | Butiken ser namn och e-post för sina egna ärenden. HQ ser bara siffror. Sparas så länge ärendet är aktivt plus ett år. | Behörighetsmatrisen oförändrad i grunden. Ny regel: personuppgifter anonymiseras ett år efter att ärendet avslutats (US-4.6). Gamla regeln "90 dagar" borttagen. |
| 9 | Ej hämtat, skadat eller försvunnet? | Ej hämtat efter 90 dagar markeras och syns för butiken. Skadat/försvunnet: butiken skriver en kommentar och kontaktar kunden. Ingen ersättning i systemet. | Gränsen ändrad från 60 till 90 dagar (US-2.6). Ny kommentarsfunktion på jobb (US-2.7). Ingen ersättningshantering. |
| 10 | Vad är viktigast, vilka siffror? | Prioritet: inlämning, butikens kö sorterad på "klar senast", kundens status. HQ vill se lagningar per butik och månad, egna mot partner, och andel för slitna. | MoSCoW följer prioriteten. Översikten (US-4.1, US-4.2) räknar lagningar per station och månad med filter Egen/Partner. Ny story US-4.5 för andel för slitna. |
