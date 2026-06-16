using TicTacToe.API.Services;
using Xunit;

namespace TicTacToe.Tests
{
    public class GameServiceTests
    {
        private GameService NewSvc() => new GameService();

        [Fact]
        public void NewGame_BoardIsEmpty()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            Assert.All(g.Board, c => Assert.Null(c));
            Assert.Equal("X", g.CurrentPlayer);
            Assert.Equal("InProgress", g.Status);
        }

        [Fact]
        public void ValidMove_PlaysCell()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            var (result, err) = svc.Move(g.Id, "X", 0, 0);
            Assert.Null(err);
            Assert.Equal("X", result!.Board[0]);
        }

        [Fact]
        public void OccupiedCell_IsRejected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            var (_, err) = svc.Move(g.Id, "O", 0, 0);
            Assert.Equal("Cell taken", err);
        }

        [Fact]
        public void OutOfBounds_IsRejected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            var (_, err) = svc.Move(g.Id, "X", 3, 0);
            Assert.Equal("Invalid cell", err);
        }

        [Fact]
        public void WrongPlayer_IsRejected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            var (_, err) = svc.Move(g.Id, "O", 0, 0);
            Assert.NotNull(err);
        }

        [Fact]
        public void TurnSwitches_AfterMove()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            var (r, _) = svc.Move(g.Id, "X", 0, 0);
            Assert.Equal("O", r!.CurrentPlayer);
        }

        [Fact]
        public void RowWin_Detected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 1, 0);
            svc.Move(g.Id, "X", 0, 1);
            svc.Move(g.Id, "O", 1, 1);
            var (r, _) = svc.Move(g.Id, "X", 0, 2);
            Assert.Equal("Won", r!.Status);
            Assert.Equal("X", r.Winner);
            Assert.Equal(new List<int> { 0, 1, 2 }, r.WinningCells);
        }

        [Fact]
        public void ColumnWin_Detected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 0, 1);
            svc.Move(g.Id, "X", 1, 0);
            svc.Move(g.Id, "O", 0, 2);
            var (r, _) = svc.Move(g.Id, "X", 2, 0);
            Assert.Equal("Won", r!.Status);
            Assert.Equal("X", r.Winner);
        }

        [Fact]
        public void DiagonalWin_Detected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 0, 1);
            svc.Move(g.Id, "X", 1, 1);
            svc.Move(g.Id, "O", 0, 2);
            var (r, _) = svc.Move(g.Id, "X", 2, 2);
            Assert.Equal("Won", r!.Status);
            Assert.Equal(new List<int> { 0, 4, 8 }, r.WinningCells);
        }

        [Fact]
        public void Draw_Detected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            // X O X / X X O / O X O
            var moves = new[] { (0,0,"X"),(0,1,"O"),(0,2,"X"),(1,1,"X"),(1,0,"X"),(1,2,"O"),(2,0,"O"),(2,1,"X"),(2,2,"O") };
            foreach (var (r, c, p) in moves) svc.Move(g.Id, p, r, c);
            Assert.Equal("Draw", svc.Get(g.Id)!.Status);
        }

        [Fact]
        public void MoveAfterWin_Rejected()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 1, 0);
            svc.Move(g.Id, "X", 0, 1);
            svc.Move(g.Id, "O", 1, 1);
            svc.Move(g.Id, "X", 0, 2); // X wins
            var (_, err) = svc.Move(g.Id, "O", 2, 0);
            Assert.Equal("Game already finished", err);
        }

        [Fact]
        public void ResetGame_ClearsBoard()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            var fresh = svc.Reset(g.Id);
            Assert.All(fresh.Board, c => Assert.Null(c));
            Assert.Empty(fresh.Moves);
            Assert.Equal("X", fresh.CurrentPlayer);
        }

        [Fact]
        public void Undo_TwoPlayer_RemovesLastMove()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 1, 1);
            var (r, err) = svc.Undo(g.Id);
            Assert.Null(err);
            Assert.Null(r!.Board[4]); // 1,1 = index 4
            Assert.Single(r.Moves);
            Assert.Equal("O", r.CurrentPlayer);
        }

        [Fact]
        public void Undo_Computer_RemovesPair()
        {
            var svc = NewSvc();
            var g = svc.Create("Computer");
            svc.Move(g.Id, "X", 2, 2); // X plays, then computer plays
            Assert.Equal(2, svc.Get(g.Id)!.Moves.Count);
            var (r, _) = svc.Undo(g.Id);
            Assert.Empty(r!.Moves);
            Assert.Equal("X", r.CurrentPlayer);
        }

        [Fact]
        public void Undo_WhenEmpty_ReturnsError()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            var (_, err) = svc.Undo(g.Id);
            Assert.Equal("Nothing to undo", err);
        }

        [Fact]
        public void Scoreboard_UpdatesOnWin()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 1, 0);
            svc.Move(g.Id, "X", 0, 1);
            svc.Move(g.Id, "O", 1, 1);
            svc.Move(g.Id, "X", 0, 2);
            Assert.Equal(1, svc.GetScore().XWins);
        }

        [Fact]
        public void Scoreboard_NotDoubleUpdated()
        {
            var svc = NewSvc();
            var g = svc.Create("TwoPlayer");
            svc.Move(g.Id, "X", 0, 0);
            svc.Move(g.Id, "O", 1, 0);
            svc.Move(g.Id, "X", 0, 1);
            svc.Move(g.Id, "O", 1, 1);
            svc.Move(g.Id, "X", 0, 2); // win
            svc.Move(g.Id, "O", 2, 0); // rejected
            Assert.Equal(1, svc.GetScore().XWins);
        }

        [Fact]
        public void Computer_WinsIfItCan()
        {
            var svc = NewSvc();
            // O can win at index 2
            var board = new string?[] { "O","O",null,null,null,null,null,null,null };
            Assert.Equal(2, svc.GetComputerMove(board));
        }

        [Fact]
        public void Computer_BlocksX()
        {
            var svc = NewSvc();
            // X about to win at index 2, O should block
            var board = new string?[] { "X","X",null,null,null,null,null,null,null };
            Assert.Equal(2, svc.GetComputerMove(board));
        }

        [Fact]
        public void Computer_TakesCenter()
        {
            var svc = NewSvc();
            var board = new string?[] { "X",null,null,null,null,null,null,null,null };
            Assert.Equal(4, svc.GetComputerMove(board));
        }
    }
}
