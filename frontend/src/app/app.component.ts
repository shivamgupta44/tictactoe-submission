import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GameService } from './services/game.service';
import { Game, Scoreboard } from './models/models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  game: Game | null = null;
  scoreboard: Scoreboard = { xWins: 0, oWins: 0, draws: 0 };
  mode = 'TwoPlayer';
  error = '';

  constructor(private gameSvc: GameService) {}

  ngOnInit() {
    this.startNewGame();
    this.loadScore();
  }

  startNewGame() {
    this.gameSvc.createGame(this.mode).subscribe({
      next: g => { this.game = g; this.error = ''; },
      error: () => this.error = 'Could not reach backend. Is it running on port 5000?'
    });
  }

  switchMode(m: string) {
    this.mode = m;
    this.startNewGame();
  }

  clickCell(i: number) {
    if (!this.game) return;
    if (this.game.status !== 'InProgress') return;
    if (this.game.board[i]) return;
    if (this.mode === 'Computer' && this.game.currentPlayer === 'O') return;

    const row = Math.floor(i / 3);
    const col = i % 3;

    this.gameSvc.makeMove(this.game.id, this.game.currentPlayer, row, col).subscribe({
      next: g => { this.game = g; this.loadScore(); },
      error: err => this.error = err.error?.error || 'Move failed'
    });
  }

  undo() {
    if (!this.game) return;
    this.gameSvc.undo(this.game.id).subscribe({
      next: g => { this.game = g; this.loadScore(); },
      error: err => this.error = err.error?.error || 'Undo failed'
    });
  }

  resetGame() {
    if (!this.game) return;
    this.gameSvc.resetGame(this.game.id).subscribe({
      next: g => { this.game = g; this.error = ''; }
    });
  }

  resetScore() {
    this.gameSvc.resetScoreboard().subscribe({
      next: s => this.scoreboard = s
    });
  }

  loadScore() {
    this.gameSvc.getScoreboard().subscribe({
      next: s => this.scoreboard = s
    });
  }

  isWinCell(i: number) {
    return this.game?.winningCells?.includes(i) ?? false;
  }

  get statusMsg() {
    if (!this.game) return '';
    if (this.game.status === 'Won') return `Player ${this.game.winner} wins!`;
    if (this.game.status === 'Draw') return "It's a draw!";
    return `${this.game.currentPlayer}'s turn`;
  }

  get canUndo() {
    return !!this.game && this.game.moveHistory.length > 0;
  }
}
