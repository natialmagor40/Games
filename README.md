# Battleship Game (React + C# .NET)

Simple Battleship game with a React frontend and an ASP.NET Core minimal API backend.

## Prerequisites
- Node.js 18+ and npm
- .NET SDK 8.0+

## Run Backend (API)
From the project root:

```powershell
cd backend/Battleship.Api
dotnet restore
dotnet run --urls http://localhost:5174
```

The API will start at `http://localhost:5174`.

## Run Frontend (React)
Open a new terminal in the project root:

```powershell
cd frontend
npm install
npm run dev
```

The app will be available at `http://localhost:5173`.

## CORS / Configuration
The backend allows CORS from `http://localhost:5173` by default. To change the frontend origin, set configuration key `FrontendOrigin` (environment variable or appsettings) accordingly.

## API Overview
- `POST /game` -> `{ gameId }`
- `GET /game/{id}` -> game state (AI ships hidden)
- `POST /game/{id}/place` -> place player's fleet
- `POST /game/{id}/fire` -> fire at AI

## Notes
- The AI places ships randomly and follows a simple "random shots with repeat on hit" rule.
- The frontend auto-places the player's ships with a deterministic layout for quick play.


