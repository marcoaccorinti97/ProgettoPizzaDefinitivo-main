# Team 1 Backend Prompts

## Team1-Auth-Agent

Objective: deliver staff login, customer register/login, refresh token flow, and admin-only staff management.

Constraints:
- Follow role matrix from project plan.
- Enforce deactivated account lockout.
- Keep endpoints stable and explicit.

Definition of done:
- `/api/auth/login`, `/api/auth/register`, `/api/auth/customer/login`, `/api/auth/refresh` implemented.
- `/api/users` GET/POST/PATCH admin-only.
- Unit tests for success and failure paths.

## Team1-Reservation-Agent

Objective: implement pending-confirmation reservation lifecycle with email confirmation token.

Definition of done:
- Reservation creation starts `PendingConfirmation`.
- Token expires in 30 minutes.
- Conflict returns HTTP 409.

## Team1-OrderKitchen-Agent

Objective: implement polling-friendly kitchen queue and order status lifecycle.

Definition of done:
- Queue endpoint optimized for frequent polling.
- Order status transitions validated.
