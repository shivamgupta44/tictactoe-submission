using TicTacToe.API.Models;

namespace TicTacToe.API.Services
{
    public class GameService
    {
        private readonly Dictionary<string, Game> _games = new();

        // win combos by index
        private readonly int[][] _wins = new[]
        {
            new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8},
            new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
            new[]{0,4,8}, new[]{2,4,6}
        };

        public Game Create(string mode)
        {
            var game = new Game { Mode = mode };
            _games[game.Id] = game;
            return game;
        }

        public Game? Get(string id)
        {
            _games.TryGetValue(id, out var g);
            return g;
        }

        public (Game? game, string? error) Move(string id, string player, int row, int col)
        {
            if (!_games.TryGetValue(id, out var game))
                return (null, "Game not found");

            if (game.Status != "InProgress")
                return (game, "Game already finished");

            if (game.CurrentPlayer != player)
                return (game, $"Not {player}'s turn");

            if (row < 0 || row > 2 || col < 0 || col > 2)
                return (game, "Invalid cell");

            int idx = row * 3 + col;
            if (game.Board[idx] != null)
                return (game, "Cell taken");

            ApplyMove(game, player, row, col);

            // computer plays right after in computer mode
            if (game.Mode == "Computer" && game.Status == "InProgress")
            {
                int cpuIdx = GetComputerMove(game.Board);
                ApplyMove(game, "O", cpuIdx / 3, cpuIdx % 3);
            }

            return (game, null);
        }

        private void ApplyMove(Game game, string player, int row, int col)
        {
            int idx = row * 3 + col;
            game.Board[idx] = player;

            game.Moves.Add(new MoveEntry
            {
                Number = game.Moves.Count + 1,
                Player = player,
                Row = row,
                Col = col,
                BoardAfter = (string?[])game.Board.Clone()
            });

            var (winner, cells) = CheckWin(game.Board);
            if (winner != null)
            {
                game.Status = winner == "Draw" ? "Draw" : "Won";
                game.Winner = winner == "Draw" ? null : winner;
                game.WinningCells = cells;

                if (!game.ScoreRecorded)
                {
                    RecordScore(game);
                    game.ScoreRecorded = true;
                }
            }
            else
            {
                game.CurrentPlayer = player == "X" ? "O" : "X";
            }
        }

        private (string? winner, List<int> cells) CheckWin(string?[] board)
        {
            foreach (var combo in _wins)
            {
                var a = board[combo[0]];
                if (a != null && a == board[combo[1]] && a == board[combo[2]])
                    return (a, combo.ToList());
            }
            if (board.All(c => c != null))
                return ("Draw", new List<int>());

            return (null, new List<int>());
        }

        // simple priority: win > block > center > corner > any
        public int GetComputerMove(string?[] board)
        {
            var empty = Enumerable.Range(0, 9).Where(i => board[i] == null).ToList();

            foreach (var i in empty)
            {
                var tmp = (string?[])board.Clone();
                tmp[i] = "O";
                if (CheckWin(tmp).winner == "O") return i;
            }

            foreach (var i in empty)
            {
                var tmp = (string?[])board.Clone();
                tmp[i] = "X";
                if (CheckWin(tmp).winner == "X") return i;
            }

            if (board[4] == null) return 4;

            var corners = new[] { 0, 2, 6, 8 }.Where(i => board[i] == null).ToList();
            if (corners.Any()) return corners[new Random().Next(corners.Count)];

            return empty.First();
        }

        public (Game? game, string? error) Undo(string id)
        {
            if (!_games.TryGetValue(id, out var game))
                return (null, "Game not found");

            if (game.Moves.Count == 0)
                return (game, "Nothing to undo");

            bool wasFinished = game.Status != "InProgress";

            if (game.Mode == "TwoPlayer")
            {
                game.Moves.RemoveAt(game.Moves.Count - 1);
            }
            else
            {
                // remove computer move + the human move before it
                game.Moves.RemoveAt(game.Moves.Count - 1);
                if (game.Moves.Count > 0)
                    game.Moves.RemoveAt(game.Moves.Count - 1);
            }

            // roll back the score if game was done
            if (wasFinished && game.ScoreRecorded)
            {
                RevertScore(game);
                game.ScoreRecorded = false;
            }

            Restore(game);
            return (game, null);
        }

        private void Restore(Game game)
        {
            if (game.Moves.Count == 0)
            {
                game.Board = new string?[9];
                game.CurrentPlayer = "X";
                game.Status = "InProgress";
                game.Winner = null;
                game.WinningCells = new();
                return;
            }

            var last = game.Moves.Last();
            game.Board = (string?[])last.BoardAfter.Clone();

            // renumber
            for (int i = 0; i < game.Moves.Count; i++)
                game.Moves[i].Number = i + 1;

            var (winner, cells) = CheckWin(game.Board);
            if (winner != null && winner != "Draw")
            {
                game.Status = "Won";
                game.Winner = winner;
                game.WinningCells = cells;
            }
            else if (winner == "Draw")
            {
                game.Status = "Draw";
                game.Winner = null;
                game.WinningCells = new();
            }
            else
            {
                game.Status = "InProgress";
                game.Winner = null;
                game.WinningCells = new();
                game.CurrentPlayer = last.Player == "X" ? "O" : "X";
            }
        }

        public Game Reset(string id)
        {
            if (!_games.TryGetValue(id, out var existing))
                throw new Exception("Game not found");

            var fresh = new Game { Id = id, Mode = existing.Mode };
            _games[id] = fresh;
            return fresh;
        }

        // --- scoreboard (just kept in memory here) ---

        private static readonly Scoreboard _score = new();

        public Scoreboard GetScore() => _score;

        public void ResetScore()
        {
            _score.XWins = 0;
            _score.OWins = 0;
            _score.Draws = 0;
        }

        private void RecordScore(Game game)
        {
            if (game.Status == "Won" && game.Winner == "X") _score.XWins++;
            else if (game.Status == "Won" && game.Winner == "O") _score.OWins++;
            else if (game.Status == "Draw") _score.Draws++;
        }

        private void RevertScore(Game game)
        {
            if (game.Status == "Won" && game.Winner == "X") _score.XWins = Math.Max(0, _score.XWins - 1);
            else if (game.Status == "Won" && game.Winner == "O") _score.OWins = Math.Max(0, _score.OWins - 1);
            else if (game.Status == "Draw") _score.Draws = Math.Max(0, _score.Draws - 1);
        }
    }
}
