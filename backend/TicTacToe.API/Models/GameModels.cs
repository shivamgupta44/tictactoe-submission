namespace TicTacToe.API.Models
{
    public class Game
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string?[] Board { get; set; } = new string?[9];
        public string CurrentPlayer { get; set; } = "X";
        public string Mode { get; set; } = "TwoPlayer"; // TwoPlayer or Computer
        public string Status { get; set; } = "InProgress"; // InProgress, Won, Draw
        public string? Winner { get; set; }
        public List<int> WinningCells { get; set; } = new();
        public List<MoveEntry> Moves { get; set; } = new();
        public bool ScoreRecorded { get; set; } = false;
    }

    public class MoveEntry
    {
        public int Number { get; set; }
        public string Player { get; set; } = "";
        public int Row { get; set; }
        public int Col { get; set; }
        public string Position => $"Row {Row + 1}, Column {Col + 1}";
        // snapshot so undo can restore
        public string?[] BoardAfter { get; set; } = new string?[9];
    }

    public class Scoreboard
    {
        public int XWins { get; set; }
        public int OWins { get; set; }
        public int Draws { get; set; }
    }
}
