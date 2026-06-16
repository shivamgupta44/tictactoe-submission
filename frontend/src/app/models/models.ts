export interface Game {
  id: string;
  board: (string | null)[];
  currentPlayer: string;
  mode: string;
  status: string;
  winner: string | null;
  winningCells: number[];
  moveHistory: MoveEntry[];
}

export interface MoveEntry {
  number: number;
  player: string;
  position: string;
  row: number;
  col: number;
}

export interface Scoreboard {
  xWins: number;
  oWins: number;
  draws: number;
}
