# Smart League Manager API

A robust RESTful API built with **.NET 8** and **C#** for managing football leagues, teams, players, and matches. The system automatically calculates league standings and player statistics based on match results.

## Technologies Used
- **Framework:** .NET 8 (ASP.NET Core Web API)
- **Language:** C#
- **Database:** PostgreSQL (Containerized via Docker)
- **ORM:** Entity Framework Core
- **Documentation:** Swagger / OpenAPI

## Key Features
- **League Table Auto-Calculation:** The system automatically updates points, goals scored, goals conceded, and goal differences whenever a new match result is posted.
- **Match Logic:** Handles complex match events including regular goals and own goals (which correctly assign points to the opposing team).
- **Top Scorers:** Tracks individual player statistics dynamically.
- **Relational Database Design:** Proper use of Foreign Keys and constraints between Teams, Players, Matches, and Goals.
- **DTO Pattern:** Utilizes Data Transfer Objects to separate database entities from API contracts.

## Prerequisites
To run this project locally, you will need:
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- EF Core CLI tools (`dotnet tool install --global dotnet-ef`)

## How to Run

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/pakosiek/SmartLeagueManager.git](https://github.com/pakosiek/SmartLeagueManager.git)
   cd SmartLeagueManager
   ```

2. **Start PostgreSQL via Docker:**
   Make sure Docker Desktop is running, then spin up a PostgreSQL container matching the default connection string in `appsettings.json`:
   ```bash
   docker run --name smartleague-db -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=admin123 -e POSTGRES_DB=smartleague -p 5432:5432 -d postgres
   ```
   *(Note: If port `5432` is already occupied by a local PostgreSQL instance on your machine, map the container to a different port, e.g. `-p 5433:5432`, and update `Port=5433` in `appsettings.json`.)*

3. **Restore dependencies and apply database migrations:**
   ```bash
   dotnet restore
   dotnet ef database update
   ```

4. **Run the API:**
   ```bash
   dotnet run
   ```

5. **Explore the API via Swagger:**
   Once the application starts, check the console output for the listening port (e.g., `http://localhost:5117`) and open Swagger UI in your browser:
   ```text
   http://localhost:<port>/swagger
   ```
