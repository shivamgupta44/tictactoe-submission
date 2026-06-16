# Tic Tac Toe

Angular frontend + .NET 8 backend. Built as part of an ABB Test Exercise.

## Stack

- **Frontend**: Angular 17 (standalone), TypeScript, SCSS
- **Backend**: .NET 8 Web API, in-memory storage
- **Tests**: xUnit (backend), Jasmine/Karma (frontend)

---

## Running locally

### Backend

You need .NET 8 SDK installed.

```bash
cd backend/TicTacToe.API
dotnet run
```

Runs on `http://localhost:5000`. You can hit `/api/games` to verify.

### Frontend

Node 18+ and Angular CLI required (`npm install -g @angular/cli`).

```bash
cd frontend
npm install
ng serve
```

Open `http://localhost:4200`.

---

## Running tests

**Backend:**
```bash
cd backend/TicTacToe.Tests
dotnet test
```

**Frontend:**
```bash
cd frontend
ng test
# or headless:
ng test --watch=false --browsers=ChromeHeadless
```

---

## API endpoints

| Method | URL | What it does |
|--------|-----|--------------|
| POST | `/api/games` | Start a new game. Body: `{ "mode": "TwoPlayer" }` or `"Computer"` |
| GET | `/api/games/{id}` | Get game state |
| POST | `/api/games/{id}/moves` | Make a move. Body: `{ "player": "X", "row": 0, "col": 0 }` |
| POST | `/api/games/{id}/undo` | Undo last move(s) |
| POST | `/api/games/{id}/reset` | Reset the board (scoreboard stays) |
| GET | `/api/scoreboard` | Get scores |
| POST | `/api/scoreboard/reset` | Clear scores |

Example game state response:
```json
{
  "id": "...",
  "board": ["X", null, null, null, "O", null, null, null, null],
  "currentPlayer": "X",
  "mode": "TwoPlayer",
  "status": "InProgress",
  "winner": null,
  "winningCells": [],
  "moveHistory": [
    { "number": 1, "player": "X", "position": "Row 1, Column 1", "row": 0, "col": 0 },
    { "number": 2, "player": "O", "position": "Row 2, Column 2", "row": 1, "col": 1 }
  ]
}
```

---

## Design decisions

**Undo after game completion (Option B)**: I went with Option B — undo is allowed even after a game ends, and the scoreboard gets rolled back accordingly. Feels more natural than locking the board.

**Computer move is server-side**: When you play in computer mode, the backend handles the computer's move immediately after yours in the same API call. Simpler than polling or a second request.

**Board as flat array**: The 3x3 board is stored as `string?[9]`, accessed via `row * 3 + col`. Win patterns are just hardcoded index triples. Clean and easy to reason about.

**Single GameService, no repositories**: Since it's all in-memory and the spec doesn't require persistence, I kept it simple — one service handles both game state and the scoreboard. If this needed a DB, I'd split it out.

---

## Known limitations

- State resets if the server restarts (in-memory only)
- No multi-game lobby — one game per session
- Computer AI is basic (win/block/center/corner) — not minimax

---

## Assumptions

- Undo in computer mode removes both the computer's last move and the human move before it together
- Scoreboard only updates once per game, even if the same game completion state is checked multiple times
- Reset Game clears the board but does not affect the scoreboard

---

## AI Tools and Workflow

Used GitHub Copilot during development for boilerplate and repetitive code (model setup, DTO classes, basic controller structure). The core game logic — win detection, undo behavior, scoreboard rollback, computer move priority — was written and reviewed manually to make sure it matched the spec correctly.

Prompts were mostly around scaffolding: setting up the Angular standalone component structure, wiring HttpClient, and getting the xUnit test project set up. The actual decisions around Option B undo behavior, how to store board snapshots per move for undo restore, and the computer AI priority order were worked through independently.

Everything was reviewed line by line before finalising — especially the undo + scoreboard interaction, which had a subtle bug (double-counting on repeated state checks) that I caught and fixed by adding the `ScoreRecorded` flag.

---

## API Documentation

All game operations go through the backend REST API. The frontend never computes game state locally — it just renders what the backend returns.

| Method | Endpoint | Request Body | Description |
|--------|----------|--------------|-------------|
| POST | `/api/games` | `{ "mode": "TwoPlayer" \| "Computer" }` | Create a new game session |
| GET | `/api/games/{id}` | — | Get current game state |
| POST | `/api/games/{id}/moves` | `{ "player": "X", "row": 0, "col": 0 }` | Submit a move |
| POST | `/api/games/{id}/undo` | — | Undo last move (or move pair in Computer mode) |
| POST | `/api/games/{id}/reset` | — | Reset board, keep scoreboard |
| GET | `/api/scoreboard` | — | Get current scores |
| POST | `/api/scoreboard/reset` | — | Clear all scores |

**Game state response shape:**
```json
{
  "id": "guid",
  "board": ["X", null, null, null, "O", null, null, null, null],
  "currentPlayer": "X",
  "mode": "TwoPlayer",
  "status": "InProgress",
  "winner": null,
  "winningCells": [],
  "moveHistory": [
    { "number": 1, "player": "X", "position": "Row 1, Column 1", "row": 0, "col": 0 }
  ]
}
```

Status values: `InProgress`, `Won`, `Draw`

The backend validates all moves and returns a `400` with an `error` field for invalid ones (occupied cell, out of bounds, wrong player, game already finished).

---

## Future Improvements

- Minimax algorithm for the computer opponent — current priority-based logic can be beaten with the right sequence
- Persistent storage (SQLite or PostgreSQL) so games survive a server restart
- Support for multiple concurrent game sessions with a lobby/room system
- WebSocket support for real-time two-player over network instead of same-device play
- Better mobile layout — currently usable on laptop but not optimised for small screens
