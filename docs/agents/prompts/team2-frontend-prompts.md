# Team 2 Frontend Prompts

## Team2-Core-App-Agent

Objective: establish single Angular app shell with JWT session, interceptor, route guards, and role-based navigation.

Definition of done:
- Login flow integrated with backend auth endpoints.
- Role guard blocks unauthorized routes.
- Polling service scaffolded for kitchen/table-map modules.

## Role UX agents

- Admin-UX-Agent: user-management screens only.
- SuperAdmin-UX-Agent: operations modules.
- Kitchen-UX-Agent: queue and end-of-day inventory review.
- Waiter-UX-Agent: orders and reservations.
- Host-UX-Agent: table map and reservations.
- Customer-UX-Agent: public menu, account, reservations.

Definition of done:
- Each role sees only allowed views.
- Shared component patterns used consistently.
- Polling intervals respected (3-5 seconds).
