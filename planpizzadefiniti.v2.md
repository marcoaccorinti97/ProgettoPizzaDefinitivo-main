## Plan: Proseguimento Demo Gestionale

Proseguire in modo incrementale la codebase reale, mantenendo stabili i flussi gia funzionanti (auth, reservations, users) e chiudendo prima i gap ad alto impatto demo: kitchen queue, menu availability, inventory end-of-day, reporting base.

## Steps
1. Fase A - Baseline e stabilizzazione rapida.
2. Fase B - Kitchen Queue (priorita Critica).
3. Fase C - Menu Availability (priorita Alta).
4. Fase D - Inventory End-of-Day (priorita Alta).
5. Fase E - Reporting Base (priorita Media).
6. Fase F - Hardening e verifica finale.

## Decisioni confermate
- Fonte di verita: codice reale nel repository.
- Priorita: kitchen queue prima, poi menu + inventory, poi reporting.
- Scope MVP confermato: kitchen queue, menu availability, inventory end-of-day, reporting base.
- Ruoli demo attivi: Admin, SuperAdmin, Kitchen, Waiter, Host, Customer.
- Conferma email: mock/logging per questa fase.
- Error policy prenotazioni: HTTP 409 con messaggio semplice.
- Qualita minima: unit test mirati oltre smoke.
- Frontend strategy: pagine operative minime prima, poi rifiniture UX.
