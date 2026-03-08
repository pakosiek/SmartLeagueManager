 # Smart League Manager API

A robust RESTful API built with **.NET 8** and **C#** for managing football leagues, teams, players, and matches. The system automatically calculates league standings and player statistics based on match results.

## Technologies Used
* **Framework:** .NET 8 (ASP.NET Core Web API)
* **Language:** C#
* **Database:** PostgreSQL (Containerized via Docker)
* **ORM:** Entity Framework Core
* **Documentation:** Swagger / OpenAPI

## Key Features
* **League Table Auto-Calculation:** The system automatically updates points, goals scored, goals conceded, and goal differences whenever a new match result is posted.
* **Match Logic:** Handles complex match events including regular goals and own goals (which correctly assign points to the opposing team).
* **Top Scorers:** Tracks individual player statistics dynamically.
* **Relational Database Design:** Proper use of Foreign Keys and constraints between Teams, Players, Matches, and Goals.
* **DTO Pattern:** Utilizes Data Transfer Objects to separate database entities from API contracts.

## Prerequisites
To run this project locally, you will need:
* [.NET 8 SDK](https://dotnet.microsoft.com/download)
* [Docker Desktop](https://www.docker.com/products/docker-desktop)

## How to Run

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/pakosiek/SmartLeagueManager.git]
   cd SmartLeagueManager