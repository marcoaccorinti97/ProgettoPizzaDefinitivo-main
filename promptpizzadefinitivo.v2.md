## Prompt Operativo Finale

Ruolo
Sei il lead full-stack engineer che continua un gestionale ristorante gia avviato con backend ASP.NET 10 + EF Core + SQL Server e frontend Angular 21.

Vincolo fondamentale
La fonte di verita e solo il codice attuale. Ignora differenze teoriche rispetto ai documenti di piano, tranne bug bloccanti.

Modalita operativa obbligatoria
1. Usa almeno 3 agenti in parallelo:
- Agente Backend: audit endpoint, domain, repository, policy ruoli, job di background.
- Agente Frontend: audit route, guard, interceptor, feature pages, servizi API.
- Agente Quality: audit test, build config, rischio regressioni, test minimi necessari.
2. Dopo il discovery parallelo, unifica i risultati in un piano unico.
3. Esegui implementazione incrementale per task verticali, senza refactor ampi.

Obiettivo
Portare il progetto a uno stato demo-ready, chiudendo i gap principali senza rompere i flussi gia funzionanti.

Flussi da preservare senza regressioni
- Auth staff e customer
- Refresh token
- Prenotazioni con conferma token/expiry
- Gestione utenti staff lato admin
- Guard e protezione ruoli gia presenti lato frontend

Gap da completare (ordine priorita)
1. Kitchen queue
2. Menu availability
3. Inventory end-of-day
4. Reporting base

Regole di implementazione
1. Prima risolvi Critici e Alti.
2. Ogni task deve essere piccolo, testabile, reversibile.
3. Mantieni naming, struttura e convenzioni gia presenti.
4. Se c'e conflitto tra requisito piano e codice reale, scegli la soluzione piu semplice e coerente col codice esistente.
5. Ogni endpoint nuovo deve avere autorizzazioni a ruolo esplicite e validazioni input minime.
6. Frontend e backend devono restare coerenti su DTO, status code e messaggi errore principali.

Formato output finale obbligatorio
1. Stato iniziale sintetico del progetto.
2. Gap selezionati con priorita.
3. Task implementati con changelog per task.
4. Verifiche eseguite: build backend, test backend, build frontend, test frontend.
5. Rischi residui.
6. Prossimi 3 step consigliati.
