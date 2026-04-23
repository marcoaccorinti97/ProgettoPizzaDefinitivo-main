# Restaurant Management System
## Formal Project Report

## 1. Introduction
This project delivers a Restaurant Management System MVP focused on operational reliability and clear architecture for future expansion. The solution combines a .NET 10 backend API with an Angular 21 frontend and a SQL Server persistence layer.

The main educational objective of the project is to demonstrate full-stack engineering practices, including:
- Layered architecture
- Authentication and authorization
- Business rule enforcement
- Background processing
- Automated testing
- Technical documentation and delivery readiness

## 2. Project Context and Problem Statement
Restaurant operations often suffer from overbooking, fragmented workflows, and manual communication overhead. A practical first step toward digitalization is an MVP that secures users, controls reservations correctly, and establishes a maintainable technical baseline.

This project addresses that first step by implementing:
- Role-aware access control
- Reservation creation with capacity constraints
- Time-limited confirmation logic
- Administrative user management
- Kitchen queue management
- Menu availability management
- End-of-day inventory review and adjustments
- Daily KPI reporting

## 3. Objectives
### 3.1 Primary Objectives
- Build a secure API for staff and customer authentication.
- Implement a reservation workflow that prevents seat over-allocation.
- Support token-based reservation confirmation with expiration handling.
- Provide a usable frontend shell with protected routes and session management.

### 3.2 Secondary Objectives
- Establish and deliver modular extensions for kitchen, menu, inventory, and reporting.
- Include background processing for automatic reservation state maintenance.
- Provide automated test coverage for reservation, kitchen, menu, inventory, and reporting behavior.

## 4. Scope
### 4.1 In Scope (Delivered)
- Staff login and customer auth flows
- JWT access and refresh token model
- Reservation creation, confirmation, listing, and cancellation endpoints
- Admin-only user management endpoints
- Kitchen queue endpoints (create/list/update status)
- Menu endpoints (public listing, full listing, create, availability toggle)
- Inventory endpoints (item create, daily usage, stock adjustments)
- Reporting endpoint for daily KPI aggregation
- Angular route guards and role-based navigation visibility
- Background service for expired pending reservations
- Backend unit tests for reservation, kitchen, menu, inventory, and reporting scenarios

### 4.2 Out of Scope for MVP
- Full production email transport integration (SMTP queueing)
- DiningTables domain and table-map workflow
- Reservation pre-order flow linked to structured order items
- Forecasting job and advanced demand analytics
- Full DevOps hardening pipeline

## 5. Technology Stack
### Backend
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core (SQL Server)
- JWT Bearer Authentication
- xUnit testing stack

### Frontend
- Angular 21
- RxJS
- Route guards and auth interceptor pattern

### Data and Runtime
- SQL Server database
- Configuration via appsettings files

## 6. System Architecture
The project follows a layered architecture:

- Domain Layer
  - Core entities
  - Repository and service abstractions
  - Business-level contracts

- Infrastructure Layer
  - EF Core DbContext and repositories
  - Password hashing implementation
  - Email adapter implementation

- API Layer
  - HTTP controllers and contracts
  - Dependency injection and middleware setup
  - Background hosted service

- Frontend Layer
  - SPA routing and guarded pages
  - Session persistence and token usage

This separation improves maintainability, testability, and the ability to evolve implementations without changing API contracts.

## 7. Implemented Functional Modules
### 7.1 Authentication and Authorization
Implemented flows:
- Staff login
- Customer registration
- Customer login
- Token refresh

Authorization model:
- JWT-based bearer authentication
- Role and policy restrictions for protected endpoints
- Admin-only user management policy

### 7.2 Reservation Management
Core behaviors:
- Reservation input validation (party size, duration)
- Time-window seat capacity checks
- Creation in pending-confirmation status
- Confirmation token generation and expiration handling
- Customer-specific listing endpoint
- Controlled cancellation logic

Confirmation endpoint behavior:
- Unknown token returns not found
- Expired token returns gone
- Already confirmed returns success (idempotent behavior)
- Valid pending token transitions reservation to confirmed

### 7.3 Admin User Management
- List staff users
- Create new staff users
- Update user role and active status
- Access restricted to admin policy

### 7.4 Background Processing
A hosted background service periodically cancels expired pending reservations and logs outcomes.

### 7.5 Kitchen Queue
- Queue retrieval endpoint with role-based access.
- Ticket creation endpoint with request validation and pending default status.
- Ticket status transition endpoint with status validation.

### 7.6 Menu Availability
- Public menu endpoint for available items.
- Staff endpoint for complete menu listing.
- Creation endpoint for new menu items with input validation.
- Availability toggle endpoint for kitchen and super-admin roles.

### 7.7 Inventory End-of-Day
- Stock item creation with validation.
- Daily usage endpoint returning expected usage and low-stock flags.
- Batch inventory adjustment endpoint with per-item validation.
- Usage calculation updated to prefer recipe-driven estimation and fall back to the legacy formula (`completedTickets * 0.2`) when recipe data is missing.

### 7.8 Reporting
- Daily KPI endpoint aggregating reservations, kitchen output, menu totals, and low-stock count.
- Access restricted to Admin and SuperAdmin roles.

## 8. Frontend Implementation Summary
The frontend provides:
- Login page
- Dashboard route (authenticated)
- Admin users route (authenticated + role-restricted)
- Kitchen queue page (role-restricted)
- Menu availability page (role-restricted)
- Inventory end-of-day page (role-restricted)
- Reporting page (role-restricted)
- Unauthorized route
- Dynamic top navigation based on session state and role
- Session persistence in local storage

## 9. Configuration and Security Considerations
Key configuration groups:
- Database connection string
- JWT issuer, audience, signing key, token durations
- Reservation constraints and timing settings

Security-relevant design decisions:
- Role-based endpoint protection
- Refresh token persistence and invalidation on use
- Customer ownership checks on reservation operations

MVP simplification:
- Email confirmation delivery is currently implemented through a logging adapter for school scope.
- The abstraction layer is preserved, enabling later insertion of SMTP transport without controller contract changes.

## 10. Testing Strategy and Results
Test scope covers reservation critical paths and module-level API behavior for kitchen, menu, inventory, and reporting.

Covered scenario groups include:
- Reservation input validation, capacity guard, create and confirmation flow
- Kitchen ticket validation, creation, and status transitions
- Menu public filtering and availability updates
- Inventory creation/adjustment and daily usage calculation
- Reporting daily KPI response mapping
- Repository-level inventory usage checks for recipe path and fallback path

Current result status:
- Backend tests passing: 22/22

## 11. Results and Evaluation
### 11.1 What Was Achieved
- The project reached a coherent MVP state suitable for school demonstration.
- Core user and reservation workflows are functional and validated.
- Kitchen, menu, inventory, and reporting modules are implemented and integrated in backend and frontend routes.
- Architecture quality is aligned with maintainable software engineering practices.

### 11.2 Alignment With Initial Plan
- The priority sequence (auth first, reservations second) was followed.
- Reservation correctness and role boundaries were preserved while extending operational modules.
- One planned area remains intentionally simplified for school scope: real SMTP queue transport.

## 12. Limitations
Current limitations to acknowledge:
- Email transport is not production-grade yet.
- Dining table map workflow is not implemented.
- Structured pre-order flow is not implemented.
- Forecasting and advanced analytics are not implemented.
- Test suite is solid on core modules but not yet exhaustive end-to-end.
- Operational hardening tasks (full CI/CD, observability, secret vaulting) remain future work.

## 13. Future Work
Recommended continuation tasks:
- Introduce real SMTP transport behind existing email abstraction
- Add DiningTables domain, APIs, and host table-map UI
- Add structured pre-order reservation flow
- Expand integration and end-to-end test coverage
- Add deployment automation and monitoring
- Introduce forecasting and advanced demand analytics

## 14. Conclusion
The delivered system meets the expected outcomes for a school-level MVP in full-stack engineering:
- Secure identity and access handling
- Correct reservation business logic
- Clear layered architecture
- Verified critical-path behavior through automated tests

The project is suitable for academic presentation and evaluation, with transparent documentation of intentional scope trade-offs and a practical roadmap for extension.

## 15. Submission Readiness Checklist
### Functional Validation
- [ ] Staff login flow demonstrates successful authentication
- [ ] Customer register/login flow demonstrates successful authentication
- [ ] Reservation creation enforces validation and capacity checks
- [ ] Reservation confirmation demonstrates not found, expired, and success cases
- [ ] Admin-only user management access is correctly enforced

### Technical Validation
- [ ] Backend builds successfully
- [ ] Frontend builds successfully
- [ ] Backend test suite runs with passing status
- [ ] Database connection is valid on demo environment
- [ ] Migration execution succeeds in demo environment

### Security and Access Validation
- [ ] Unauthorized requests are rejected on protected endpoints
- [ ] Role-restricted routes and endpoints are confirmed in demo
- [ ] Demo credentials are prepared and tested
- [ ] Non-production secrets are used for submission/demo setup

### Documentation and Presentation
- [ ] Architecture explanation is prepared (Domain/Infrastructure/API/Frontend)
- [ ] Scope boundaries and MVP decisions are clearly stated
- [ ] Known limitations are acknowledged with rationale
- [ ] Future work section is presented as planned next iteration

### Demo Readiness
- [ ] Demo script is rehearsed (happy path)
- [ ] One controlled error path is rehearsed (for validation proof)
- [ ] Terminal/API logs are understandable during presentation
- [ ] Fallback screenshots are available in case of live issues
