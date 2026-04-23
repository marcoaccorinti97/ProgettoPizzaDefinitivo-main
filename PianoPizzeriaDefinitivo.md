## Plan: Gestionale Ristorante — Implementation Plan

TL;DR - Build a desktop-first restaurant management system (reservations, digital menu, kitchen queue, end-of-day inventory management) using ASP.NET 10 Web API + EF Core, SQL Server, and Angular 21 frontend. Prioritize an MVP in 2 months focusing on reservations with mandatory email confirmation, basic menu, kitchen queue, and a manual end-of-day inventory review process. Progress to reporting, then forecasting and loyalty.

**Steps**
1. Discovery & infra prep (1 week)
   - Provision infrastructure: SQL Server instance, application server (staging + prod), file storage for images, SMTP server or email provider for confirmation emails.
   - Define secrets via environment variables or a local secrets file per environment; keep out of repo.
   - Scaffolding repos: `restaurant-api` (.NET 10) and `restaurant-web` (Angular 21).

2. Schema & Domain Modeling (1 week)
   - Design DB schema with RowVersion on critical tables.
   - Implement EF Core entities and initial migrations.
   - Create basic seed data for dining tables, menu, ingredients.
   - Include `Users` table (staff accounts), `Customers` table (customer accounts), and confirmation token fields on `Reservations`.

3. Core APIs (3 weeks)
   - Implement REST endpoints for Reservations, Orders, Menu, Inventory, DiningTables, Users, Customers.
   - Implement public auth endpoints: customer register and login, staff login.
   - Implement public reservation confirmation endpoint (token-based, no auth).
   - Reservation logic: atomic capacity checks using DB transaction + UPDLOCK and return 409 on conflicts. All reservations start as PendingConfirmation and trigger an email regardless of who creates them.
   - Design polling-friendly GET endpoints (lightweight, filterable, ETag-ready) for kitchen and host screens.
   - Implement end-of-day inventory endpoints: daily usage summary and manual stock adjustment.

4. Frontend — Desktop-first UX (3 weeks parallel)
   - Build role-specific views: Admin user management panel, SuperAdmin back-office, Kitchen board + end-of-day inventory review, Waiter order/reservation panel, Host table map, Customer reservation portal.
   - Implement role-based UI, login using JWT tokens.
   - Implement short-interval polling (3–5s) on kitchen and table-map views.

5. Kitchen & Inventory Flow (2–3 weeks)
   - Implement end-of-day inventory review: daily usage calculation from served orders via RecipeLines, manual stock adjustment form, low-stock alerts on submit.
   - Implement order flow: ticket lifecycle from creation to served.
   - Email service implementation: SMTP adapter, confirmation email template, retry logic.

6. Reporting & Basic Forecasting (2–3 weeks)
   - Implement daily covers/orders/reservations reports, weekly inventory reports.
   - Add scheduled job for simple statistical forecast (MVP: moving-average + weather adjustment).

7. Harden, CI/CD, Testing, and Handoff (2 weeks)
   - Add GitHub Actions pipelines for backend and frontend, run tests and linting, deploy to staging and then prod.
   - Load test reservation and order flows, add monitoring and alerts.

**Relevant files (suggested)**
- `backend/src/Restaurant.Api` — Web API project (controllers, DTOs)
- `backend/src/Restaurant.Domain` — Entities, value objects, domain services
- `backend/src/Restaurant.Infrastructure` — EF Core DbContext, migrations, email service (SMTP adapter)
- `backend/src/Restaurant.Workers` — background jobs (unconfirmed reservation expiry, reminders, forecasting) as IHostedService
- `frontend/src/app` — Angular modules and components
- `infra/` — server provisioning scripts (your responsibility)
- `.github/workflows/backend.yml` and `frontend.yml` — CI/CD pipelines

---

**Functional Analysis (6.1)**

- Personas
  - Admin: manages staff user accounts only (create, edit, assign roles, deactivate). No access to any operational module.
  - SuperAdmin (Back Office): manages menu, ingredients, inventory, dining tables, orders, and reservations. Full operational access. Cannot manage user accounts.
  - Kitchen Staff: manages menu item availability (mark available/unavailable), performs end-of-day inventory review (checks used ingredients and adjusts stock quantities), manages orders (accept, progress, mark ready). No access to reservations or user management.
  - Waiter: manages reservations (create, confirm, cancel — always providing a customer email), manages orders (create, update, assign to table), views menu. No access to inventory or user management.
  - Host / Front Desk: manages reservations (table map view, walk-ins — always providing a customer email), views menu. Focused on door and seating; does not create orders.
  - Customer: registers and logs in with a personal account. Browses public menu (no login required), reserves a table, optionally pre-orders food at booking time, views and cancels their own reservations. Must confirm any reservation via email within 30 minutes.

- Problem statement
  - Short-term: avoid overbooking, reduce order friction at peak, ensure staff see clear and up-to-date instructions, keep inventory accurate via daily manual review.
  - Long-term: reduce waste and automate purchasing via demand forecasting.

- Key user stories (numbered, testable)
  1. As a Customer, I can register an account with email and password. Acceptance: POST /api/auth/register creates a Customer record and returns a JWT; duplicate email returns 409.
  2. As a Customer, I can log in and receive a JWT. Acceptance: POST /api/auth/login returns a valid JWT with Customer role claim on correct credentials; returns 401 otherwise.
  3. As a Customer, I can reserve a table for N people at a chosen time and receive a confirmation or a conflict error (409) if capacity is unavailable. Acceptance: API returns 201 with reservationId and status PendingConfirmation; confirmation email sent within seconds.
  4. As a Customer, I can browse the restaurant menu without logging in. Acceptance: GET /api/restaurants/{rid}/menu returns available items with no auth token required.
  5. As a Customer, I can optionally pre-order menu items at reservation time. Acceptance: pre-order items stored and linked to the reservation; no stock check performed at this stage.
  6. As a Customer, I can confirm my reservation by clicking the link in the email within 30 minutes. Acceptance: GET /api/reservations/confirm?token={guid} sets status to Confirmed if token is valid and not expired; returns a clear error if expired.
  7. As a Customer, I can view and cancel my own reservations. Acceptance: GET /api/customers/me/reservations returns only the authenticated customer's reservations; DELETE cancels it.
  8. As a Host or Waiter, I can create a reservation on behalf of a customer by providing their email. Acceptance: reservation created with status PendingConfirmation; confirmation email sent to the provided email address.
  9. As a Host, I can view a regularly refreshed table map. Acceptance: UI reflects reservations within one polling cycle (≤5s) of a change.
  10. As a Waiter, I can create and manage orders for tables, including walk-in orders. Acceptance: order created via POST returns 201 and is visible on the kitchen board within one polling cycle.
  11. As a Waiter, I can create, view, and cancel reservations. Acceptance: same business rules as Host, customer email mandatory.
  12. As a Kitchen Staff, I can see a prioritized ticket queue with item status and timers and mark items Ready. Acceptance: new tickets appear within one polling cycle.
  13. As a Kitchen Staff, I can mark a menu item as unavailable. Acceptance: availability flag updated; menu endpoint reflects change immediately.
  14. As a Kitchen Staff, I can perform an end-of-day inventory review: the system shows expected ingredient usage based on today's served orders, and I can adjust each ingredient's current stock quantity accordingly. Acceptance: GET /api/restaurants/{rid}/inventory/daily-usage returns per-ingredient expected usage; POST /api/restaurants/{rid}/inventory/adjust updates OnHandQty and triggers low-stock alerts where applicable.
  15. As a SuperAdmin, I get low-stock alerts and weekly inventory reports. Acceptance: alert shown in UI when OnHand <= ReorderLevel.
  16. As a SuperAdmin, I can set minimum thresholds and expiration dates for ingredients. Acceptance: expired items flagged in UI and included in weekly report.
  17. As an Admin, I can create, edit, and deactivate staff accounts and assign roles. Acceptance: POST /api/users creates account; PATCH /api/users/{id} updates role; deactivated users cannot log in.
  18. As a System, if a reservation is not confirmed via email within 30 minutes, it is automatically cancelled. Acceptance: background worker runs every 5 minutes; reservations with ConfirmationTokenExpiresAt <= now and status PendingConfirmation are set to Cancelled.
  19. As a System, prevent double allocation of the same table/time window. Acceptance: DB constraints and transactions ensure conflicts return 409.

- Use cases
  - Customer registers, browses menu, reserves table with optional pre-order, confirms via email, manages own bookings.
  - Staff (Waiter or Host) creates reservation, provides customer email, customer confirms via email.
  - Walk-in order: waiter creates order, assigns table, kitchen proceeds.
  - Kitchen performs end-of-day inventory review: reviews expected usage, adjusts stock quantities manually.
  - SuperAdmin manages tables, menu, and ingredients.
  - Admin manages staff accounts and roles.
  - Forecast generation and auto shopping list creation.

---

**System Architecture (6.2)**

- High-level textual architecture
  - Clients: Angular web app (desktop-first, staff) + mobile-responsive reservation portal (customers). Connect to backend via REST with JWT authentication. Staff UI state refreshed via polling.
  - API Layer: ASP.NET Core Web API (stateless), handles REST endpoints, authentication, and validation. Menu, auth, and confirmation endpoints are public/unauthenticated.
  - Data Layer: SQL Server with EF Core ORM and migrations; use RowVersion and transactional patterns. Staff accounts and customer accounts stored in separate tables.
  - Email Layer: `IEmailService` abstraction with an SMTP implementation. Called after reservation creation to send the confirmation email. Configurable provider (any SMTP server).
  - Background workers: `IHostedService` implementations for unconfirmed reservation expiry (every 5 min), reservation reminders (24h/6h/1h), and forecasting jobs.
  - Storage: local filesystem or any file server for menu images; store relative URLs in DB.
  - Observability: structured logging via Serilog, file/console sinks.

- Module decomposition
  - Auth Module: staff login, customer register/login, JWT issuance, token validation middleware.
  - Reservation Module: reservation controller, table allocation service, reservation validator, email confirmation flow, reminder scheduler. Accessible by Host, Waiter, SuperAdmin, and authenticated Customers (own only).
  - Menu Module: menu CRUD, image upload, availability toggle. Write access for SuperAdmin and Kitchen; read access (public) for everyone.
  - Inventory Module: manual stock adjustment, end-of-day usage review, low-stock alerts. Write access for SuperAdmin and Kitchen Staff.
  - Order/Kitchen Module: order creation API, per-station queue endpoints, ticket lifecycle. Write access for Waiter and Kitchen; read access for SuperAdmin.
  - Reporting & Forecasting Module: reporting endpoints, forecast job, weather adapter. SuperAdmin only.
  - User Management Module: staff CRUD. Admin only.

- Roles and module access matrix:

  | Module            | Admin | SuperAdmin | Kitchen | Waiter | Host | Customer      |
  |-------------------|-------|------------|---------|--------|------|---------------|
  | Menu              | —     | R/W        | R/W     | R      | R    | R (public)    |
  | Reservations      | —     | R/W        | —       | R/W    | R/W  | R/W (own)     |
  | Orders            | —     | R/W        | R/W     | R/W    | —    | —             |
  | Inventory         | —     | R/W        | R/W     | —      | —    | —             |
  | DiningTables      | —     | R/W        | —       | R      | R    | —             |
  | Reporting         | —     | R/W        | —       | —      | —    | —             |
  | Staff Users       | R/W   | —          | —       | —      | —    | —             |
  | Customer Accounts | —     | —          | —       | —      | —    | R/W (own)     |

- API structure & example endpoints (REST)
  - `POST /api/auth/login` — staff login, public
  - `POST /api/auth/register` — customer registration, public
  - `POST /api/auth/customer/login` — customer login, public
  - `GET  /api/reservations/confirm?token={guid}` — email confirmation, public, no auth
  - `GET  /api/restaurants/{rid}/menu` — public, no auth required
  - `PATCH /api/menu-items/{id}/availability` — Kitchen and SuperAdmin only
  - `POST /api/restaurants/{rid}/reservations`
  - `GET  /api/customers/me/reservations` — Customer only
  - `DELETE /api/reservations/{id}` — Customer (own), Waiter, Host, SuperAdmin
  - `GET  /api/restaurants/{rid}/dining-tables`
  - `GET  /api/restaurants/{rid}/dining-tables/map` — polled every 3–5s
  - `POST /api/restaurants/{rid}/orders`
  - `PATCH /api/orders/{id}/status`
  - `GET  /api/restaurants/{rid}/inventory` — current stock quantities
  - `GET  /api/restaurants/{rid}/inventory/daily-usage` — end-of-day expected usage summary
  - `POST /api/restaurants/{rid}/inventory/adjust` — manual stock adjustment, Kitchen and SuperAdmin
  - `GET  /api/restaurants/{rid}/kitchen/queue` — polled every 3s
  - `GET  /api/users` — Admin only
  - `POST /api/users` — Admin only
  - `PATCH /api/users/{id}` — Admin only

- Data flow between modules
  - Reservation created (by any role) → table capacity check → Reservation written with status PendingConfirmation + ConfirmationToken + 30min expiry → IEmailService sends confirmation email → customer clicks link → public confirm endpoint validates token → status set to Confirmed.
  - Reservation not confirmed within 30 min → background worker sets status to Cancelled.
  - Order creation (by Waiter) → StockHold not needed → inline creation → kitchen board reflects ticket on next poll.
  - End of day → Kitchen opens daily-usage view → system shows expected ingredient consumption from today's Served orders × RecipeLines → kitchen adjusts OnHandQty per ingredient → low-stock check runs per adjustment.
  - Admin user management → create/update Users record → JWT role claim reflects new role on next login.

---

**Database Design (6.3)**

- ER diagram (textual):
  - Restaurants 1:n DiningTables
  - Restaurants 1:n MenuItems
  - MenuItems n:m Ingredients via RecipeLines
  - Ingredients 1:1 StockItems
  - Orders 1:n OrderItems
  - OrderItems → MenuItems
  - Orders → Reservation (optional)
  - Reservations → Customer (nullable — null for staff-created without a customer account)
  - Users stores staff accounts (Admin, SuperAdmin, Kitchen, Waiter, Host)
  - Customers stores customer accounts separately from staff

- Key tables, relationships, constraints:
  - `Reservations` enforces `StartTime` and `EndTime`. Capacity check via UPDLOCK on `DiningTables` and `Reservations`. `RowVersion` detects concurrent updates. `CustomerEmail` is mandatory regardless of who creates the reservation — used as the target for the confirmation email. `CustomerId` is nullable (null = staff-created for a non-registered customer). `ConfirmationToken` is a GUID generated at creation. `ConfirmationTokenExpiresAt` is CreatedAt + 30 minutes. Status enum: `PendingConfirmation`, `Confirmed`, `Cancelled`, `NoShow`, `Completed`.
  - `StockItems` with `OnHandQty`, `ReorderLevel`, `Unit`, `RowVersion`. No automated deduction — quantities are updated manually by kitchen at end of day.
  - `DiningTableGroups` stubs the table-combining feature; `DiningTables` carries a nullable `TableGroupId`.
  - `Users` stores `Id`, `Username`, `PasswordHash`, `Role` (enum: Admin/SuperAdmin/Kitchen/Waiter/Host), `IsActive`, `CreatedAt`. Managed exclusively by Admin.
  - `Customers` stores `Id`, `Email` (unique), `PasswordHash`, `FullName`, `Phone`, `IsActive`, `CreatedAt`. Self-registered via public endpoint.

- Renamed tables for clarity:

  | Previous name           | New name            | Reason                                           |
  |-------------------------|---------------------|--------------------------------------------------|
  | `Tables`                | `DiningTables`      | Avoids collision with the word "table" in DB context |
  | `TableGroups`           | `DiningTableGroups` | Consistency with above                           |
  | `InventoryItems`        | `StockItems`        | More intuitive for restaurant staff              |
  | `MenuItemIngredients`   | `RecipeLines`       | Makes the join table's purpose obvious           |

- Inventory consistency strategy
  - No automated stock deduction or hold system. StockItems.OnHandQty is a manually managed quantity.
  - At end of day, kitchen uses the daily-usage endpoint to see expected consumption: `SUM(OrderItem.Quantity × RecipeLine.QuantityPerPortion)` across all `Served` orders for the current day, grouped by ingredient.
  - Kitchen reviews this summary, compares against actual stock, and submits adjustments via the inventory/adjust endpoint. Each adjustment call sets `OnHandQty` to the value the kitchen enters and runs a low-stock check.
  - Low-stock alert fires when `OnHandQty <= ReorderLevel` after any adjustment.

---

**Domain Logic (6.4)**

- Reservation creation and email confirmation flow (detailed)
  - Input: partySize, startTime, durationMinutes, customerEmail (mandatory), optional table preference, optional pre-order items, optional CustomerId (if authenticated customer).
  - Callable by: Host, Waiter, SuperAdmin (staff path — email provided manually), and authenticated Customer (email taken from their account).
  - Steps:
    1. Normalize times to restaurant timezone and compute `endTime = startTime + durationMinutes`.
    2. Load candidate DiningTables that are `IsActive` and have `Seats >= partySize`.
    3. Check overlapping reservations: SELECT with UPDLOCK on `DiningTables` and `Reservations`; return 409 on conflict.
    4. Generate `ConfirmationToken` (GUID) and set `ConfirmationTokenExpiresAt = UtcNow + 30 minutes`.
    5. Create `Reservation` with status `PendingConfirmation` and pre-order items if provided. Commit transaction.
    6. Call `IEmailService.SendConfirmationAsync(customerEmail, token, reservationDetails)`. Email contains booking details and a confirmation link to `{frontendUrl}/confirm?token={guid}`.
    7. Return 201 with reservationId and status PendingConfirmation.
  - Confirmation endpoint (`GET /api/reservations/confirm?token={guid}`, public):
    1. Find Reservation by ConfirmationToken. If not found, return 404.
    2. If status is already Confirmed, return 200 (idempotent).
    3. If ConfirmationTokenExpiresAt <= UtcNow, return 410 Gone with message "Confirmation link expired."
    4. Set status to Confirmed, clear ConfirmationToken. Commit.
    5. Return 200 with confirmation details.
  - On cancel (by Customer for own reservation, or by Waiter/Host/SuperAdmin, or by background worker on expiry): set status to Cancelled.
  - Edge cases:
    - If email send fails after reservation is committed: reservation stays as PendingConfirmation; a retry job resends the email. Reservation is not rolled back.
    - If the same token is clicked twice: second click returns 200 with no DB change (idempotent).
    - Staff-created reservation with no registered customer: email is still sent to the provided address; CustomerId remains null.

- End-of-day inventory review logic
  - Triggered manually by Kitchen Staff at end of service via the Kitchen UI.
  - `GET /api/restaurants/{rid}/inventory/daily-usage` calculates per-ingredient expected usage:
    - Query all `OrderItems` linked to `Orders` with status `Served` and `UpdatedAt` within today (restaurant local date).
    - For each OrderItem, multiply `Quantity × RecipeLine.QuantityPerPortion` for each ingredient in that menu item's recipe.
    - Aggregate by ingredient. Return list of `{ IngredientId, IngredientName, Unit, ExpectedUsage, CurrentOnHand, ReorderLevel }`.
  - Kitchen reviews the list, enters actual remaining quantities per ingredient.
  - `POST /api/restaurants/{rid}/inventory/adjust` accepts `[{ ingredientId, newOnHandQty, notes }]` and for each:
    1. Updates `StockItems.OnHandQty` to the submitted value.
    2. If `newOnHandQty <= ReorderLevel`, triggers a low-stock alert (UI banner for SuperAdmin).
    3. Logs the adjustment with timestamp and who submitted it (optional audit trail).
  - This process is idempotent: kitchen can re-submit adjustments multiple times during the same day if needed.

- Reservation cancellation logic
  - Customer can cancel own reservations (status PendingConfirmation or Confirmed) via DELETE /api/reservations/{id}.
  - Staff (Waiter, Host, SuperAdmin) can cancel any reservation.
  - Background worker cancels all PendingConfirmation reservations where ConfirmationTokenExpiresAt <= UtcNow, runs every 5 minutes.

- Customer account logic
  - Self-registration via public endpoint; email must be unique. Password hashed with bcrypt.
  - Customer logs in and receives a JWT with a Customer role claim.
  - Customer can only read and cancel reservations where `CustomerId` matches their own ID. Any attempt to access other customers' data returns 403.
  - Admin cannot manage customer accounts; only the customer themselves can update their own profile.

- Staff user management logic
  - Admin creates staff accounts with a role assignment. Password hashed with bcrypt.
  - Admin can change a staff member's role; change takes effect on next login.
  - Admin can deactivate a staff account; auth middleware rejects tokens for deactivated accounts.
  - No self-registration for staff; all staff accounts are created by Admin.

- Forecasting approach (MVP vs Advanced)
  - MVP: historical covers/orders per day/hour, moving averages weighted by day-of-week and recent trend, adjusted by holiday and weather multiplier. Store in `DemandForecasts` table. Scheduled job runs weekly/daily.
  - Advanced (Phase 3): time-series models (Prophet or ARIMA) or ML model (XGBoost/LightGBM). Train offline, deploy as containerized API, add feedback loop and automated retraining.

---

**Integration Design (6.5)**

- Email service
  - Interface: `IEmailService` with method `SendConfirmationAsync(string toEmail, string token, ReservationDetails details)`.
  - Implementation: SMTP adapter using `System.Net.Mail` or a library such as MailKit. Configured via environment variables (SMTP host, port, credentials, sender address).
  - Email content: restaurant name, customer name, date/time, party size, pre-order summary (if any), confirmation link (`{frontendUrl}/confirm?token={guid}`), expiry notice (30 minutes).
  - Retry logic: if the initial send fails, a short background queue retries up to 3 times with exponential backoff before logging a permanent failure. The reservation is not cancelled due to email failure — the background worker handles expiry only if the customer never confirms.
  - Reminder emails (24h/6h/1h before) for Confirmed reservations are sent by the same service using separate templates.

- Weather API integration
  - Use a provider (OpenWeatherMap or Meteostat) to fetch forecast for restaurant coordinates.
  - Scheduled job fetches next 7–14 days of hourly weather and stores features used by the forecasting job.
  - Rate-limiting, caching, and fallback to last-known data if provider is unavailable.

---

**Frontend Architecture (6.6)**

- Angular module structure
  - Core Module: auth interceptors, layout, polling service, JWT handling for staff and customer tokens.
  - Auth Module: staff login form, customer login and registration forms.
  - Reservation Module: reservation creation form (customerEmail always required), booking calendar, table map. Accessible by Host, Waiter, SuperAdmin. Customer portal shows own reservations with cancel action.
  - Kitchen Module: order board, ticket details, per-station views, menu availability toggle, end-of-day inventory review form (shows expected usage, allows quantity entry per ingredient).
  - Waiter Module: order creation, table assignment, reservation management panel.
  - Inventory Module: stock list, low-stock alerts, manual adjustment history. SuperAdmin only.
  - User Management Module: staff user list, create/edit form, role assignment. Admin only.
  - Reporting Module: daily/weekly dashboards. SuperAdmin only.
  - Public Menu Module: unauthenticated menu browsing.
  - Customer Portal Module: customer login/register, reservation list, cancel action.

- Polling strategy
  - Kitchen board polls `GET /api/restaurants/{rid}/kitchen/queue` every 3s.
  - Host and Waiter table map poll `GET /api/restaurants/{rid}/dining-tables/map` every 5s.
  - Endpoints support ETags; unchanged responses return 304.
  - Polling stops on component destroy.

- State management
  - RxJS services + BehaviorSubjects for MVP. NgRx added only if complexity grows.

- Role-based UI rendering
  - JWT role claims drive route guards and conditional rendering.
  - Public menu and auth routes have no guard.
  - Customer portal guarded by Customer claim only.
  - End-of-day inventory review visible only to Kitchen role.

---

**DevOps & Deployment (6.7)**

- CI/CD pipeline outline
  - Backend pipeline (GitHub Actions): build, test, publish artifact, deploy to staging, run smoke tests, manual approval, deploy to production.
  - Frontend pipeline: install, build Angular, lint/test, deploy to static hosting.
  - Migration strategy: EF migrations run in a controlled deployment step; maintenance window for major schema changes.

- Environment separation
  - Environments: `dev`, `staging`, `prod`. Configuration via environment variables. Separate DB instances and file storage per environment.

- Configuration management
  - Secrets (DB connection string, JWT signing key, SMTP credentials, weather API key) in environment variables or secrets file excluded from version control.

---

**Risk Analysis (6.8)**

- No-show problem
  - Mitigation: mandatory email confirmation within 30 minutes eliminates passive no-shows at booking time. Background worker auto-cancels unconfirmed reservations, freeing the slot. Reminders sent 24h/6h/1h before for Confirmed reservations. No-show rates tracked in reports.

- Stock inaccuracy
  - Mitigation: end-of-day kitchen review provides a daily reconciliation point. Low-stock alerts fire immediately on each adjustment. SuperAdmin reviews weekly inventory reports. No automated deduction means no risk of system errors causing incorrect quantities — all changes are intentional and human-verified.

- Concurrency issues
  - Mitigation: UPDLOCK on DiningTables and Reservations rows during reservation creation. RowVersion for optimistic retries on inventory adjustments.

- Email delivery failure
  - Mitigation: retry queue with exponential backoff (3 attempts). Permanent failures logged and surfaced to SuperAdmin. Reservation stays PendingConfirmation — it will auto-cancel if never confirmed, which is the correct behavior.

- Polling overhead
  - Mitigation: ETag/304 support. Configurable polling intervals. SSE or WebSockets available as Phase 2 upgrade with no schema change.

---

**Implementation Roadmap (6.9)**

- Phase 1 (MVP — 8 weeks)
  - Goals: prevent overbooking, mandatory email confirmation, basic menu, kitchen queue, end-of-day inventory management, customer self-service.
  - Deliverables:
    - DB schema + EF Core migrations (DiningTables, DiningTableGroups, Reservations with confirmation fields, MenuItems, Ingredients, RecipeLines, StockItems, Orders, OrderItems, Users, Customers).
    - Staff auth: login, JWT, role middleware.
    - Customer auth: register, login, customer JWT, own-data access control.
    - Reservation API: capacity check, confirmation token generation, email send, confirm endpoint (public).
    - Background worker: unconfirmed reservation expiry every 5 minutes; reminder emails.
    - Email service: SMTP adapter, confirmation template, reminder templates, retry queue.
    - Desktop-first Angular UI: host table map (polled), reservation form (customerEmail mandatory), menu management.
    - Waiter UI: reservation panel, order creation.
    - Kitchen UI: order board, menu availability toggle, end-of-day inventory review form.
    - Customer portal: register, login, view and cancel own reservations, public menu browsing, confirmation landing page.
    - Inventory endpoints: daily-usage summary, manual adjust with low-stock alerts.
    - Admin user management: create/edit staff, assign roles, deactivate.
    - CI/CD pipelines.
  - Priorities: reservation correctness + email confirmation > customer auth > kitchen board > inventory review > cosmetic UI.

- Phase 2 — reporting & automation (6–10 weeks)
  - Goals: automated reporting, low-stock email alerts, table combining.
  - Deliverables:
    - Weekly inventory reports with low-stock summary sent by email.
    - Admin UI for ingredient expiration tracking.
    - Reconciliation view: expected usage vs actual daily adjustments over time.
    - DiningTableGroups UI for host-managed table combining.
    - Background worker promoted to separate Worker Service if load requires it.
  - Dependencies: Phase 1 complete.

- Phase 3 — forecasting & loyalty (8–12 weeks)
  - Goals: demand forecasting, auto shopping list, loyalty system.
  - Deliverables:
    - Forecasting pipeline (MVP statistical model), weather API integration.
    - Auto-generated purchase suggestions and shopping list.
    - Loyalty system: customer points tracking, discount cards.
    - Advanced forecasting model (ML) and automated retraining pipeline.
  - Dependencies: 6+ weeks of production data, reporting module stable.

---

**Verification**

1. Unit & integration tests: reservation creation, email send trigger, confirmation token validation, expiry cancellation, end-of-day usage calculation, role-based access enforcement, customer data isolation.
2. End-to-end tests: customer register → reserve → email confirm → kitchen serves order → end-of-day inventory review. Staff creates reservation → customer email received → confirmed → served.
3. Load tests: reservation endpoints under concurrent load with <200ms median; email send does not block response.
4. Acceptance criteria for MVP: no overbooking, all reservations trigger email, unconfirmed reservations auto-cancel after 30 min, kitchen daily-usage summary matches served order data, each role sees only permitted modules.
5. Production smoke tests after deployments: key workflows verified; email delivery confirmed; alert on failure.

---

**Decisions & Assumptions**

- Desktop-first UX for staff; mobile-responsive for customer portal.
- Six roles: Admin (users only), SuperAdmin (operations only), Kitchen, Waiter, Host, Customer. Admin and SuperAdmin fully separated — neither accesses the other's domain.
- Customer email is mandatory for every reservation regardless of who creates it — it is the delivery address for the confirmation link.
- All reservations start as PendingConfirmation and require email confirmation within 30 minutes, including staff-created ones.
- Inventory is managed manually: no automated stock deduction. End-of-day review by Kitchen is the single reconciliation mechanism.
- No payment system in scope.
- Polling for UI refresh in MVP; SSE/WebSocket upgrade available in Phase 2.
- Infra provisioning handled outside this plan.
- Advanced ML forecasting is Phase 3 only.

---

**Further Considerations**

1. Table combinatorics: `DiningTableGroups` entity stubbed in Phase 1 schema; full host UI in Phase 2.
2. Offline mode for kitchen: local caching and resync to be evaluated in Phase 2.
3. Polling → push upgrade: ETag-compatible endpoints can switch to SSE/WebSocket in Phase 2 with no schema change.
4. Customer account security: bcrypt passwords, short JWT expiry, refresh tokens, rate-limiting on auth endpoints.
5. Email provider flexibility: `IEmailService` abstraction allows switching from SMTP to any provider (SendGrid, Mailgun, etc.) by swapping the implementation without touching business logic.
