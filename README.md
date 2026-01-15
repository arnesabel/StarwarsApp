# Star Wars Starships Web Application

A full-stack web application built with .NET and Blazor Server that allows authenticated users to view and filter starships from the Star Wars universe using the [SWAPI.tech API](https://swapi.tech).

## What It Does

This application provides a web interface for authenticated users to:
- Browse a complete list of starships from the Star Wars universe
- Filter starships by manufacturer using a dropdown selector
- View detailed information about each starship in a table format

The app fetches real-time data from the SWAPI.tech API and requires user authentication to access the starships listing.

## How It's Composed

The application is structured as a **4-layer architecture** with clear separation of concerns:

1. **Presentation Layer (StarWars.Web)**: Blazor Server UI components, pages, and user interactions
2. **Application Layer (StarWars.Application)**: Business logic, service interfaces, and data transfer objects
3. **Domain Layer (StarWars.Domain)**: Core business entities and repository contracts
4. **Infrastructure Layer (StarWars.Infrastructure)**: Data persistence (EF Core/SQLite), external API clients, and infrastructure services

Each layer has a specific responsibility and communicates with adjacent layers through well-defined interfaces, following clean architecture principles.

## Features

- **User Authentication**: Simple username/password authentication (admin/admin123)
- **Starships Listing**: View all starships in a table format
- **Manufacturer Filtering**: Filter starships by manufacturer using a dropdown
- **Real-time Data**: Fetches live data from the SWAPI.tech API

## Architecture

The application follows **N-Layer Architecture** with **Domain-Driven Design (DDD)**:

### Layers

- **StarWars.Web**: Blazor Server components, pages, and UI
- **StarWars.Application**: Business logic, service interfaces, and DTOs
- **StarWars.Domain**: Core entities and repository interfaces
- **StarWars.Infrastructure**: Data access, API clients, and infrastructure services

## Technology Stack

- .NET 8.0+
- Blazor Server
- Entity Framework Core with SQLite
- Bootstrap 5
- SWAPI.tech API

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later

### Setup

```bash
# Clone and navigate
cd StarwarsApp

# Restore dependencies
dotnet restore

# Build
dotnet build

# Run database migrations
cd src/StarWars.Infrastructure
dotnet ef database update --startup-project ../StarWars.Web

# Run application
cd ../StarWars.Web
dotnet run
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`.

## Authentication

**Default Credentials:**
- Username: `admin`
- Password: `admin123`

Authentication state is managed using browser `sessionStorage`. All pages except Home and Login require authentication.

## Project Structure

```
StarwarsApp/src/
├── StarWars.Domain/          # Domain entities and interfaces
├── StarWars.Application/      # Business logic and services
├── StarWars.Infrastructure/  # Data access and external APIs
└── StarWars.Web/            # Blazor UI components
```

## Key Components

- **Starships.razor**: Main page with starships table and filter
- **Login.razor**: Authentication page
- **StarWarsApiClient**: HTTP client for SWAPI.tech integration
- **AuthService**: Authentication business logic
- **UserRepository**: User data access

## Implementation

Built incrementally in 5 slices:
1. Project configuration
2. Starships feature with mock data
3. Manufacturer filter
4. Real API integration
5. Authentication

See `PLAN.md` for detailed implementation instructions.

## Database

- **SQLite** database (`starwars.db`)
- Auto-created on first run
- Migrations in `src/StarWars.Infrastructure/Migrations/`

## Configuration

`src/StarWars.Web/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=starwars.db"
  }
}
```

## Troubleshooting

- **Database issues**: Run `dotnet ef database update`
- **Build errors**: Ensure .NET 8.0+ SDK is installed
- **API issues**: Verify internet connection and SWAPI.tech accessibility
