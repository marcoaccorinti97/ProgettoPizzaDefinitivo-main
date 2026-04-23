# ProgettoPizzaDefonitivo

![.NET](https://img.shields.io/badge/.NET-10.0-blue)
![Angular](https://img.shields.io/badge/Angular-21.2-red)
![Status](https://img.shields.io/badge/Status-DemoReady-orange)
![License](https://img.shields.io/badge/License-MIT-green)

Restaurant Management System built for school delivery with ASP.NET Core, EF Core, SQL Server, and Angular.

## Overview

The project includes:
- Auth for staff and customers with JWT and refresh token
- Reservation flow with token confirmation and expiry worker
- Staff user management for admin role
- Kitchen queue operations
- Menu availability management
- Inventory end-of-day workflow with usage estimation and fallback strategy
- Daily reporting KPIs

## Quick Start

### Backend

```bash
cd backend
dotnet restore
dotnet build
dotnet run --project src/Restaurant.Api/Restaurant.Api.csproj
```

### Frontend

```bash
cd frontend
npm install
npm run build
npm start
```

## Documentation

- [Project Technical Documentation](PROJECT_DOCUMENTATION.md)
- [School Project Report](SCHOOL_PROJECT_REPORT.md)
- [Operational Prompt](promptpizzadefinitivo.v2.md)

## Team Collaboration

- Contribution rules: [CONTRIBUTING.md](CONTRIBUTING.md)
- Ownership map: [.github/CODEOWNERS](.github/CODEOWNERS)

## License

MIT - see [LICENSE](LICENSE).
