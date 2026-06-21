# Club Management System

Cloud-based private club management platform inspired by modern membership systems. This repository starts with the **Membership** module and is designed to grow into a full platform (statements, analytics, finance, and more).

## Tech Stack

| Layer | Technology |
|-------|------------|
| Frontend | React 19 + TypeScript + Vite |
| Backend | .NET 10 Web API |
| Architecture | Clean Architecture (Domain → Application → Infrastructure → API) |
| Database | SQL Server (LocalDB for development) |
| ORM | Entity Framework Core |

## Project Structure

```
ClubManagementSystem/
├── client/                          # React frontend
├── src/
│   ├── ClubManagementSystem.Domain/         # Entities, enums, repository interfaces
│   ├── ClubManagementSystem.Application/    # DTOs, services, validators
│   ├── ClubManagementSystem.Infrastructure/   # EF Core, repositories, migrations
│   └── ClubManagementSystem.API/              # REST API controllers
└── ClubManagementSystem.sln
```

## Membership Module (Current)

- Member CRUD (create, read, update, soft delete)
- Search and filter by status / membership type
- Pagination
- Validation with FluentValidation
- Modern React UI with list, detail, and form views

### Member fields

Member number, name, email, phone, date of birth, membership type (Full, Social, Junior, Corporate, Honorary), status (Pending, Active, Inactive, Suspended), join/expiration dates, address, and notes.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- SQL Server LocalDB (included with Visual Studio) or SQL Server Express

## Getting Started

### 1. Backend

```powershell
cd D:\Rakesh\ClubManagementSystem
dotnet restore
dotnet ef database update --project src/ClubManagementSystem.Infrastructure --startup-project src/ClubManagementSystem.API
dotnet run --project src/ClubManagementSystem.API
```

API runs at `https://localhost:7215` (Swagger UI in Development).

Update `src/ClubManagementSystem.API/appsettings.json` if you use a different SQL Server connection string.

### 2. Frontend

```powershell
cd D:\Rakesh\ClubManagementSystem\client
npm install
npm run dev
```

Frontend runs at `http://localhost:5173` and proxies `/api` to the backend.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/members` | List members (search, filter, pagination) |
| GET | `/api/members/{id}` | Get member by ID |
| POST | `/api/members` | Create member |
| PUT | `/api/members/{id}` | Update member |
| DELETE | `/api/members/{id}` | Soft delete member |

## Planned Modules

- Automated monthly member statements
- Membership analytics and reporting
- Finance and billing integration
- Dynamics 365 association management integration

## License

Private project — all rights reserved.
