# 02 Kundfrågor

> **Obs:** Frågorna har inte besvarats av kunden. Caset valdes efter frågedeadline. Kolumnen "Antagande" är mina egna antaganden, inte kundens svar. Uppdateras om svar kommer.

| # | Fråga | Antagande | Påverkan på lösningen |
|---|---|---|---|
| 1 | Hur lämnas jeansen in, och krävs konto? | I butik. Inget konto; kunden får en kod och en hemlig länk. | Ingen kundinloggning; svårgissad token. |
| 2 | Vilka statusar finns och vem ändrar dem? | Inlämnad, I kö, Lagas, Klar, Hämtad, samt För sliten. Bara ansvarig station ändrar. | Statusflöde med tillåtna övergångar och historik. |
| 3 | Ska kunden få klartdatum? | Ja, ett beräknat datum som butiken kan ändra med en orsak. Ingen SMS. | Datumfält och orsak i statussidan. |
| 4 | Vem avgör att ett par är för slitet? | Butiken. Kunden accepterar rabatt eller tar tillbaka jeansen. | Eget erbjudandeflöde. |
| 5 | Hur fungerar rabattkoden? | Unik, engångs, giltig 90 dagar, skapas först när jeansen lämnats in. Värde 20 %, samma som i Nudies publika beskrivning av Re-use. | Tabell för rabattkoder. |
| 6 | Får jobb flyttas mellan butiker? | Inte i första versionen. | Flytt blir Won't. |
| 7 | Har partner samma rättigheter? | Samma som butik, bara för egen station. | Behörighet styrs av stationId. |
| 8 | Vilka personuppgifter får ses och sparas? | Namn och e-post för ansvarig station. Huvudkontoret ser bara siffror. Anonymiseras 90 dagar efter avslut. | Separata översikts-endpoints utan persondata. |
| 9 | Vad händer om ett par inte hämtas eller försvinner? | Markeras som ej hämtat efter 60 dagar; avvikelse noteras manuellt. | Flagga i kön. |
| 10 | Vad är viktigast? | 1) status för kund, 2) butikens kö, 3) översikt. | Styr MoSCoW. |

Rabattsiffran i fråga 5 kommer från https://www.nudiejeans.com/en-BG/blog/seams-like-forever
