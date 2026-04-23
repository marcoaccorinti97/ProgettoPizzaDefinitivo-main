# Restaurant Management Project Documentation

## 1. Project Overview
This project is a restaurant management MVP designed for school delivery with a clear backend/frontend split:

- Backend: ASP.NET Core Web API (.NET 10), EF Core (SQL Server), JWT authentication, role-based authorization.
- Frontend: Angular 21 SPA with route guards and session management.

Primary objective of the delivered MVP:
- Secure authentication for staff and customers.
- Reservation creation with capacity checks.
- Reservation confirmation via tokenized link within a configurable time window.
- Admin-only user management endpoints.

## 2. Repository Structure
Top-level structure:
- backend/
- frontend/
- docs/
- SESSION_HANDOFF_2026-04-20.md

Core implementation files:
- Backend composition root: backend/src/Restaurant.Api/Program.cs
- Auth API: backend/src/Restaurant.Api/Controllers/AuthController.cs
- Reservation API: backend/src/Restaurant.Api/Controllers/ReservationsController.cs
- Admin users API: backend/src/Restaurant.Api/Controllers/UsersController.cs
- Reservation background expiry worker: backend/src/Restaurant.Api/BackgroundServices/PendingReservationExpiryService.cs
- Email adapter currently in use: backend/src/Restaurant.Infrastructure/Email/LoggingEmailService.cs
- Frontend routes: frontend/src/app/app.routes.ts
- Frontend auth/session service: frontend/src/app/core/services/auth.service.ts
- Frontend shell layout: frontend/src/app/app.html
- Backend tests: backend/tests/Restaurant.Api.Tests/UnitTest1.cs

## 3. Architecture and Layers
### Backend layer responsibilities
- Restaurant.Domain:
  - Business entities (Customer, StaffUser, Reservation, RefreshTokenRecord).
  - Repository interfaces and service abstractions (for example IEmailService, IPasswordHasher).
- Restaurant.Infrastructure:
  - EF Core data access implementation.
  - Repository implementations.
  - Password hashing implementation (BCrypt).
  - Email adapter implementation (currently logging-only transport).
- Restaurant.Api:
  - HTTP contracts and controllers.
  - Authentication/authorization setup.
  - Dependency injection configuration.
  - Hosted background service for reservation expiry.

### Frontend responsibilities
- Route navigation and access control (auth and role guards).
- Login/session persistence in browser storage.
- Token forwarding through HTTP interceptor (configured in core layer).

## 4. Runtime and Configuration
Main runtime configuration lives in:
- backend/src/Restaurant.Api/appsettings.json
- backend/src/Restaurant.Api/appsettings.Development.json

Important sections:
- ConnectionStrings.DefaultConnection
- Jwt
  - Issuer
  - Audience
  - SigningKey
  - AccessTokenMinutes
  - RefreshTokenDays
- Reservations
  - MaxSeatsPerSlot
  - DefaultDurationMinutes
  - ConfirmationWindowMinutes

Current email strategy:
- Reservation confirmation delivery is intentionally simplified for school scope.
- The active adapter logs confirmation operations instead of sending real SMTP email.
- This is wired in Program.cs using LoggingEmailService.

## 5. Security Model
Implemented in backend/src/Restaurant.Api/Program.cs and controllers:

- JWT Bearer authentication.
- Authorization policy "AdminOnly".
- Role-based access in endpoints and frontend routes.

Roles in active use:
- Admin
- Customer
- Other staff roles supported in model/auth token claims via staff login path.

Auth flow summary:
1. Staff/customer logs in (or customer registers).
2. API issues access token + refresh token.
3. Frontend stores current session in localStorage.
4. Protected API endpoints require bearer token.
5. Refresh endpoint rotates refresh token and issues new access token.

## 6. API Functional Coverage
### 6.1 Authentication
File: backend/src/Restaurant.Api/Controllers/AuthController.cs

Implemented endpoints:
- POST /api/auth/login (staff login)
- POST /api/auth/register (customer registration)
- POST /api/auth/customer/login (customer login)
- POST /api/auth/refresh (token refresh)

Expected behavior:
- Invalid credentials return Unauthorized.
- Duplicate customer email on registration returns Conflict.
- Refresh token is invalidated/rotated on successful refresh.

### 6.2 Reservations
File: backend/src/Restaurant.Api/Controllers/ReservationsController.cs

Implemented endpoints:
- POST /api/restaurants/{restaurantId}/reservations (authorized)
- GET /api/reservations/confirm?token={guid} (anonymous)
- GET /api/customers/me/reservations (Customer role)
- DELETE /api/reservations/{id} (authorized, ownership checks for customer role)

Reservation rules implemented:
- Party size must be > 0.
- Duration must be > 0 (or default from configuration).
- Capacity check: overlapping seats + requested seats must not exceed Reservations.MaxSeatsPerSlot.
- New reservations are created as PendingConfirmation.
- Confirmation token expires after Reservations.ConfirmationWindowMinutes.

Confirmation endpoint behavior:
- Unknown token: 404 Not Found.
- Already confirmed: 200 OK (idempotent behavior).
- Expired token: 410 Gone.
- Valid pending token: marks reservation as Confirmed and returns 200.

### 6.3 User Management (Admin)
File: backend/src/Restaurant.Api/Controllers/UsersController.cs

Implemented endpoints (AdminOnly policy):
- GET /api/users
- POST /api/users
- PATCH /api/users/{id}

## 7. Background Processing
File: backend/src/Restaurant.Api/BackgroundServices/PendingReservationExpiryService.cs

Active behavior:
- Runs every 5 minutes.
- Cancels expired pending reservations using repository call CancelExpiredPendingAsync.
- Logs affected record count when > 0.
- Handles and logs runtime exceptions without crashing host.

## 8. Frontend Functional Coverage
### Routing
File: frontend/src/app/app.routes.ts

Implemented routes:
- /login
- /dashboard (auth required)
- /admin/users (auth + admin role)
- /unauthorized
- default and wildcard redirects

### Shell layout
File: frontend/src/app/app.html

Current topbar behavior:
- Always shows Dashboard link.
- Shows User Management link only for Admin role.
- Shows Login link if unauthenticated.
- Shows Logout button if authenticated.

### Session service
File: frontend/src/app/core/services/auth.service.ts

Implemented client-side auth/session features:
- Staff login method.
- Customer register method.
- Refresh token method.
- Logout method.
- Access token getter.
- Session persistence in localStorage.
- JWT payload decoding to expose subjectName and claims-derived info.

## 9. Testing Status
Test project:
- backend/tests/Restaurant.Api.Tests/Restaurant.Api.Tests.csproj

Frameworks/tools:
- xUnit
- Microsoft.NET.Test.Sdk
- coverlet.collector

Current backend tests in UnitTest1.cs include:
- Reservation create invalid party size -> BadRequest.
- Reservation create capacity exceeded -> Conflict.
- Reservation create success -> PendingConfirmation + email service call.
- Confirmation unknown token -> NotFound.
- Confirmation expired token -> Gone.
- Confirmation valid token -> OK + status confirmed.

Most recent validation result:
- 6 tests passed, 0 failed.

## 10. Build and Run Guide
### Backend
From backend/:
1. dotnet restore
2. dotnet run --project src/Restaurant.Api/Restaurant.Api.csproj

Optional (tests):
- dotnet test tests/Restaurant.Api.Tests/Restaurant.Api.Tests.csproj -v minimal

### Frontend
From frontend/:
1. npm install
2. npm run start

Frontend scripts (from package.json):
- start
- build
- test

## 11. What Was Followed from Initial Plan
Based on SESSION_HANDOFF_2026-04-20.md and current implementation:

Followed:
- Auth first, reservations second vertical-slice delivery.
- Config-driven reservation behavior.
- Public confirmation endpoint and protected role-scoped operations.
- EF migration-based persistence approach.

Intentional scope adjustment:
- SMTP/queue-based email transport was intentionally simplified to logging-only email for school scope while preserving IEmailService abstraction and controller contracts.

## 12. Known Limitations and Future Improvements
Current limitations (acceptable for school MVP if stated in presentation):
- Real SMTP delivery not enabled (logging-only adapter used).
- Limited automated test breadth (focus currently on reservation controller behavior).
- Frontend scope is functional but minimal in UI depth and feature completeness.
- Production hardening items (secret management, CI/CD, monitoring, rate limiting, etc.) are not fully finalized.

Suggested post-submission improvements:
- Add real email transport adapter behind IEmailService.
- Expand integration and end-to-end tests.
- Add richer frontend pages for reservations and user management UX.
- Harden deployment and operational observability.

## 13. Submission Readiness Checklist
Use this checklist before final submission and demo.

### 13.1 Core Functionality
- [ ] Staff login works and returns JWT + refresh token.
- [ ] Customer registration and customer login work.
- [ ] Reservation creation enforces party size and capacity rules.
- [ ] Reservation confirmation behaves correctly (404, 410, 200 scenarios).
- [ ] Customer reservation listing works for authenticated customer.
- [ ] Admin user endpoints are accessible only with Admin role.

### 13.2 Security and Access Control
- [ ] Protected endpoints reject anonymous requests.
- [ ] Role-based restrictions are enforced in backend and frontend route guards.
- [ ] JWT/refresh settings are valid in development config.
- [ ] No real production secret is exposed in submission material.

### 13.3 Data and Background Jobs
- [ ] Database connection is valid on presenter machine.
- [ ] Migrations apply successfully at startup.
- [ ] Pending reservation expiry background service runs and logs expected actions.

### 13.4 Frontend Readiness
- [ ] Login flow works end-to-end with backend.
- [ ] Navigation visibility changes by auth state and role.
- [ ] Unauthorized route is reachable for forbidden scenarios.

### 13.5 Quality and Verification
- [ ] Backend tests pass locally.
- [ ] Basic manual API checks pass (auth, reservation create, confirm, cancel).
- [ ] Demo script is prepared (happy path + one validation/error path).

### 13.6 Presentation Notes (Recommended)
- [ ] Clearly state MVP scope and intentional simplifications (email transport).
- [ ] Explain architecture split (Domain/Infrastructure/API + Angular frontend).
- [ ] Show at least one test file and one protected endpoint to demonstrate engineering quality.
- [ ] Mention future extensions (SMTP, broader test coverage, advanced modules).
