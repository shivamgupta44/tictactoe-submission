import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Game, Scoreboard } from '../models/models';

const API = 'http://localhost:5000/api';

@Injectable({ providedIn: 'root' })
export class GameService {
  constructor(private http: HttpClient) {}

  createGame(mode: string) {
    return this.http.post<Game>(`${API}/games`, { mode });
  }

  getGame(id: string) {
    return this.http.get<Game>(`${API}/games/${id}`);
  }

  makeMove(id: string, player: string, row: number, col: number) {
    return this.http.post<Game>(`${API}/games/${id}/moves`, { player, row, col });
  }

  undo(id: string) {
    return this.http.post<Game>(`${API}/games/${id}/undo`, {});
  }

  resetGame(id: string) {
    return this.http.post<Game>(`${API}/games/${id}/reset`, {});
  }

  getScoreboard() {
    return this.http.get<Scoreboard>(`${API}/scoreboard`);
  }

  resetScoreboard() {
    return this.http.post<Scoreboard>(`${API}/scoreboard/reset`, {});
  }
}
