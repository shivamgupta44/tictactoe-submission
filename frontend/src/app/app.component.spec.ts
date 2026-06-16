import { TestBed } from '@angular/core/testing';
import { AppComponent } from './app.component';
import { GameService } from './services/game.service';
import { of } from 'rxjs';
import { Game, Scoreboard } from './models/models';
import { provideHttpClient } from '@angular/common/http';

const mockGame: Game = {
  id: 'abc',
  board: Array(9).fill(null),
  currentPlayer: 'X',
  mode: 'TwoPlayer',
  status: 'InProgress',
  winner: null,
  winningCells: [],
  moveHistory: []
};

const mockScore: Scoreboard = { xWins: 0, oWins: 0, draws: 0 };

describe('AppComponent', () => {
  let svcSpy: jasmine.SpyObj<GameService>;

  beforeEach(async () => {
    svcSpy = jasmine.createSpyObj('GameService', [
      'createGame', 'makeMove', 'undo', 'resetGame', 'getScoreboard', 'resetScoreboard', 'getGame'
    ]);
    svcSpy.createGame.and.returnValue(of(mockGame));
    svcSpy.getScoreboard.and.returnValue(of(mockScore));
    svcSpy.makeMove.and.returnValue(of({ ...mockGame, board: ['X', ...Array(8).fill(null)], currentPlayer: 'O' }));
    svcSpy.undo.and.returnValue(of(mockGame));
    svcSpy.resetGame.and.returnValue(of(mockGame));
    svcSpy.resetScoreboard.and.returnValue(of(mockScore));

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideHttpClient(),
        { provide: GameService, useValue: svcSpy }
      ]
    }).compileComponents();
  });

  it('creates the component', () => {
    const f = TestBed.createComponent(AppComponent);
    expect(f.componentInstance).toBeTruthy();
  });

  it('calls createGame on init', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    expect(svcSpy.createGame).toHaveBeenCalledWith('TwoPlayer');
  });

  it('renders 9 cells', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    const cells = f.nativeElement.querySelectorAll('.cell');
    expect(cells.length).toBe(9);
  });

  it('shows X turn by default', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    expect(f.componentInstance.statusMsg).toContain("X's turn");
  });

  it('canUndo is false when no moves', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    expect(f.componentInstance.canUndo).toBeFalse();
  });

  it('calls makeMove when cell clicked', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    f.componentInstance.clickCell(0);
    expect(svcSpy.makeMove).toHaveBeenCalledWith('abc', 'X', 0, 0);
  });

  it('shows win message when game is won', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    f.componentInstance.game = { ...mockGame, status: 'Won', winner: 'X' };
    expect(f.componentInstance.statusMsg).toContain('X wins');
  });

  it('shows draw message', () => {
    const f = TestBed.createComponent(AppComponent);
    f.detectChanges();
    f.componentInstance.game = { ...mockGame, status: 'Draw' };
    expect(f.componentInstance.statusMsg).toContain("draw");
  });
});
