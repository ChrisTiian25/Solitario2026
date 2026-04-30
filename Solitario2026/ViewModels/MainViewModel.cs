using Solitario2026.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;

namespace Solitario2026.ViewModels
{
    // ViewModel for the main window of Solitario 2026
    public class MainViewModel : INotifyPropertyChanged
    {
        private string title = "Solitario 2026";

        // Gets or sets the window title
        public string Title
        {
            get => title;
            set
            {
                if (title != value)
                {
                    title = value;
                    OnPropertyChanged();
                }
            }
        }

        private GameSnapshot? _undoSnapshot;
        private GameSnapshot? _initialDealSnapshot;

        private bool _canUndo;
        // True if an undo snapshot is available
        public bool CanUndo
        {
            get => _canUndo;
            private set { _canUndo = value; OnPropertyChanged(); }
        }

        private bool _canAutoSolve;
        // True if the auto-solve feature can be activated
        public bool CanAutoSolve
        {
            get => _canAutoSolve;
            private set { _canAutoSolve = value; OnPropertyChanged(); }
        }

        private bool _isAutoSolving;
        // True while auto-solve is running
        public bool IsAutoSolving
        {
            get => _isAutoSolving;
            private set { _isAutoSolving = value; OnPropertyChanged(); }
        }

        private int _moveCount;
        // Number of moves made in the current game
        public int MoveCount
        {
            get => _moveCount;
            private set { _moveCount = value; OnPropertyChanged(); }
        }

        private string _elapsedTime = "0:00";
        // Formatted elapsed time string
        public string ElapsedTime
        {
            get => _elapsedTime;
            private set { _elapsedTime = value; OnPropertyChanged(); }
        }

        private readonly DispatcherTimer _autoSolveTimer;
        private readonly DispatcherTimer _gameTimer;
        private DateTime _gameStartTime;
        private bool _isGameTimerStarted;

        // Gets the stock pile
        public ObservableCollection<Card> Stock { get; }

        // Gets the waste pile
        public ObservableCollection<Card> Waste { get; }

        // Gets the foundation piles
        public ObservableCollection<Card>[] Foundations { get; }

        // Gets the tableau columns
        public ObservableCollection<Card>[] Tableaus { get; }

        // Gets the command to draw a card
        public ICommand DrawCardCommand { get; }

        // Gets the command to move a card to the foundation
        public ICommand MoveToFoundationCommand { get; }

        // Gets the command to undo the last move
        public ICommand UndoCommand { get; }

        // Gets the command to start a new game (new deck)
        public ICommand NewGameCommand { get; }

        // Gets the command to restart the same deal from scratch
        public ICommand RestartGameCommand { get; }

        // Gets the command to toggle the card back color
        public ICommand ToggleCardBackCommand { get; }

        // Gets the command to start auto-solve
        public ICommand AutoSolveCommand { get; }

        public MainViewModel()
        {
            Stock = new ObservableCollection<Card>();
            Waste = new ObservableCollection<Card>();

            Foundations = new ObservableCollection<Card>[4];
            for (int i = 0; i < Foundations.Length; i++)
                Foundations[i] = new ObservableCollection<Card>();

            Tableaus = new ObservableCollection<Card>[7];
            for (int i = 0; i < Tableaus.Length; i++)
                Tableaus[i] = new ObservableCollection<Card>();

            DrawCardCommand = new RelayCommand(DrawCard);
            MoveToFoundationCommand = new RelayCommand<Card>(MoveToFoundation);
            UndoCommand = new RelayCommand(Undo, () => CanUndo);
            NewGameCommand = new RelayCommand(StartNewGame);
            RestartGameCommand = new RelayCommand(RestartGame);
            ToggleCardBackCommand = new RelayCommand(() => IsCardBackRed = !IsCardBackRed);
            AutoSolveCommand = new RelayCommand(StartAutoSolve, () => CanAutoSolve);

            _autoSolveTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(175)
            };
            _autoSolveTimer.Tick += AutoSolveStep;

            _gameTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _gameTimer.Tick += GameTimerTick;

            StartNewGame();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? PlayerWon;

        // Checks if a card can be moved onto a tableau column
        public bool CanMoveToTableau(Card card, ObservableCollection<Card> destinationColumn)
        {
            if (card == null || destinationColumn == null) return false;

            if (destinationColumn.Count == 0)
                return card.Valore == Valore.Re;

            var topCard = destinationColumn[^1];
            if (!topCard.IsFaceUp) return false;

            if (!HasAlternateColors(card.Seme, topCard.Seme))
                return false;

            return (int)card.Valore == (int)topCard.Valore - 1;
        }

        // Moves a card (or sequence) onto a tableau column if allowed
        public void MoveToTableau(Card draggedCard, ObservableCollection<Card> destinationColumn)
        {
            if (draggedCard == null || destinationColumn == null) return;

            if (!CanMoveToTableau(draggedCard, destinationColumn)) return;

            SaveSnapshot();
            StartGameTimerIfNeeded();

            if (Waste.Contains(draggedCard))
            {
                Waste.Remove(draggedCard);
                destinationColumn.Add(draggedCard);
                MoveCount++;
                UpdateAutoSolveState();
                CheckVictory();
                return;
            }

            foreach (var foundation in Foundations)
            {
                if (foundation.Count > 0 && foundation[^1] == draggedCard)
                {
                    foundation.Remove(draggedCard);
                    destinationColumn.Add(draggedCard);
                    MoveCount++;
                    UpdateAutoSolveState();
                    CheckVictory();
                    return;
                }
            }

            foreach (var sourceColumn in Tableaus)
            {
                if (sourceColumn.Contains(draggedCard))
                {
                    int startIndex = sourceColumn.IndexOf(draggedCard);
                    var movingCards = sourceColumn.Skip(startIndex).ToList();

                    foreach (var card in movingCards)
                        sourceColumn.Remove(card);
                    foreach (var card in movingCards)
                        destinationColumn.Add(card);

                    if (sourceColumn.Count > 0)
                        sourceColumn[^1].IsFaceUp = true;

                    MoveCount++;
                    break;
                }
            }

            UpdateAutoSolveState();
            CheckVictory();
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void DrawCard()
        {
            SaveSnapshot();
            StartGameTimerIfNeeded();

            if (Stock.Count > 0)
            {
                var card = Stock[^1];
                Stock.RemoveAt(Stock.Count - 1);
                card.IsFaceUp = true;
                Waste.Add(card);
            }
            else if (Waste.Count > 0)
            {
                while (Waste.Count > 0)
                {
                    var card = Waste[^1];
                    Waste.RemoveAt(Waste.Count - 1);
                    card.IsFaceUp = false;
                    Stock.Add(card);
                }
            }

            MoveCount++;
            UpdateAutoSolveState();
        }

        private void MoveToFoundation(Card card)
        {
            if (card == null || !card.IsFaceUp) return;

            SaveSnapshot();
            StartGameTimerIfNeeded();

            MoveToFoundationInternal(card);

            MoveCount++;
            UpdateAutoSolveState();
        }

        // Internal move to foundation without saving snapshot (used by AutoSolve)
        private bool MoveToFoundationInternal(Card card)
        {
            if (card == null || !card.IsFaceUp) return false;

            Seme[] foundationSuits = { Seme.Cuori, Seme.Quadri, Seme.Fiori, Seme.Picche };

            for (int i = 0; i < Foundations.Length; i++)
            {
                var foundation = Foundations[i];

                if (card.Seme != foundationSuits[i]) continue;

                bool canPlace = foundation.Count == 0
                    ? card.Valore == Valore.Asso
                    : (int)card.Valore == (int)foundation[^1].Valore + 1;

                if (canPlace)
                {
                    if (Waste.Contains(card)) Waste.Remove(card);
                    else
                    {
                        foreach (var tableau in Tableaus)
                        {
                            if (tableau.Contains(card))
                            {
                                tableau.Remove(card);
                                if (tableau.Count > 0) tableau[^1].IsFaceUp = true;
                                break;
                            }
                        }
                    }

                    foundation.Add(card);
                    CheckVictory();
                    return true;
                }
            }

            return false;
        }

        private void StartGameTimerIfNeeded()
        {
            if (!_isGameTimerStarted)
            {
                _isGameTimerStarted = true;
                _gameStartTime = DateTime.Now;
                _gameTimer.Start();
            }
        }

        private void GameTimerTick(object? sender, EventArgs e)
        {
            var elapsed = DateTime.Now - _gameStartTime;
            ElapsedTime = $"{(int)elapsed.TotalMinutes}:{elapsed.Seconds:D2}";
        }

        private void StopGameTimer()
        {
            _gameTimer.Stop();
            _isGameTimerStarted = false;
        }

        // ═══════════════════════════════════════════════
        // AUTO-SOLVE
        // ═══════════════════════════════════════════════

        // Returns true if all cards are face-up (game is solvable automatically)
        private bool IsSolvable()
        {
            if (Stock.Count > 0) return false;
            if (Waste.Count > 0) return false;
            return Tableaus.All(col => col.All(c => c.IsFaceUp));
        }

        // Updates CanAutoSolve based on current game state
        private void UpdateAutoSolveState()
        {
            CanAutoSolve = !IsAutoSolving && IsSolvable();
        }

        // Starts the auto-solve cascade
        private void StartAutoSolve()
        {
            if (!IsSolvable()) return;

            IsAutoSolving = true;
            CanAutoSolve = false;
            CanUndo = false;
            _autoSolveTimer.Start();
        }

        // Called on each timer tick — moves one card to foundation
        private void AutoSolveStep(object? sender, EventArgs e)
        {
            // Try Waste first
            if (Waste.Count > 0 && MoveToFoundationInternal(Waste[^1]))
                return;

            // Try top card of each tableau column
            foreach (var col in Tableaus)
            {
                if (col.Count > 0 && MoveToFoundationInternal(col[^1]))
                    return;
            }

            // No more moves possible — stop
            _autoSolveTimer.Stop();
            IsAutoSolving = false;
            UpdateAutoSolveState();
        }

        // Proprietà bindabile per lo stato del retro
        public bool IsCardBackRed
        {
            get => CardBackProvider.IsRed;
            set
            {
                CardBackProvider.IsRed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CardBackMenuLabel));
            }
        }

        public string CardBackMenuLabel =>
            IsCardBackRed ? "Cambia Retro → Blu" : "Cambia Retro → Rosso";

        // Saves a snapshot of the current game state for undo
        private void SaveSnapshot()
        {
            static List<(Seme, Valore, bool)> Snap(IEnumerable<Card> cards)
                => cards.Select(c => (c.Seme, c.Valore, c.IsFaceUp)).ToList();

            _undoSnapshot = new GameSnapshot
            {
                Stock = Snap(Stock),
                Waste = Snap(Waste),
                Foundations = Foundations.Select(f => Snap(f)).ToList(),
                Tableaus = Tableaus.Select(t => Snap(t)).ToList(),
            };
            CanUndo = true;
        }

        // Restores the game state from the last undo snapshot
        private void Undo()
        {
            if (_undoSnapshot == null) return;
            RestoreSnapshot(_undoSnapshot);
            _undoSnapshot = null;
            CanUndo = false;
        }

        // Restarts the current deal from the very beginning
        private void RestartGame()
        {
            _autoSolveTimer.Stop();
            IsAutoSolving = false;
            StopGameTimer();
            MoveCount = 0;
            ElapsedTime = "0:00";
            if (_initialDealSnapshot == null) return;
            RestoreSnapshot(_initialDealSnapshot);
            _undoSnapshot = null;
            CanUndo = false;
            UpdateAutoSolveState();
        }

        // Applies a snapshot to the live collections
        private void RestoreSnapshot(GameSnapshot snap)
        {
            static void Restore(ObservableCollection<Card> col,
                                List<(Seme Seme, Valore Valore, bool IsFaceUp)> snapList)
            {
                col.Clear();
                foreach (var (seme, valore, faceUp) in snapList)
                {
                    var c = new Card(seme, valore);
                    c.IsFaceUp = faceUp;
                    col.Add(c);
                }
            }

            Restore(Stock, snap.Stock);
            Restore(Waste, snap.Waste);
            for (int i = 0; i < Foundations.Length; i++)
                Restore(Foundations[i], snap.Foundations[i]);
            for (int i = 0; i < Tableaus.Length; i++)
                Restore(Tableaus[i], snap.Tableaus[i]);
        }

        private void CheckVictory()
        {
            int total = Foundations.Sum(f => f.Count);
            if (total == 52)
            {
                _autoSolveTimer.Stop();
                IsAutoSolving = false;
                StopGameTimer();
                PlayerWon?.Invoke(this, EventArgs.Empty);
            }
        }

        public void StartNewGame()
        {
            _autoSolveTimer.Stop();
            IsAutoSolving = false;
            StopGameTimer();
            MoveCount = 0;
            ElapsedTime = "0:00";
            _undoSnapshot = null;
            CanUndo = false;

            Stock.Clear();
            Waste.Clear();
            foreach (var foundation in Foundations) foundation.Clear();
            foreach (var tableau in Tableaus) tableau.Clear();

            var deck = new Deck();
            deck.Shuffle();

            int deckIndex = deck.Cards.Count - 1;
            for (int col = 0; col < Tableaus.Length; col++)
            {
                for (int row = 0; row <= col; row++)
                {
                    deck.Cards[deckIndex].IsFaceUp = (row == col);
                    Tableaus[col].Add(deck.Cards[deckIndex]);
                    deckIndex--;
                }
            }

            while (deckIndex >= 0)
            {
                deck.Cards[deckIndex].IsFaceUp = false;
                Stock.Add(deck.Cards[deckIndex]);
                deckIndex--;
            }

            static List<(Seme, Valore, bool)> Snap(IEnumerable<Card> cards)
                => cards.Select(c => (c.Seme, c.Valore, c.IsFaceUp)).ToList();

            _initialDealSnapshot = new GameSnapshot
            {
                Stock = Snap(Stock),
                Waste = Snap(Waste),
                Foundations = Foundations.Select(f => Snap(f)).ToList(),
                Tableaus = Tableaus.Select(t => Snap(t)).ToList(),
            };

            UpdateAutoSolveState();
        }

        // Returns true if the suits are of alternate colors
        private bool HasAlternateColors(Seme suit1, Seme suit2)
        {
            bool isSuit1Red = suit1 == Seme.Cuori || suit1 == Seme.Quadri;
            bool isSuit2Red = suit2 == Seme.Cuori || suit2 == Seme.Quadri;
            return isSuit1Red != isSuit2Red;
        }
    }

    // Immutable snapshot of the game state
    internal sealed class GameSnapshot
    {
        public List<(Seme Seme, Valore Valore, bool IsFaceUp)> Stock { get; init; } = [];
        public List<(Seme Seme, Valore Valore, bool IsFaceUp)> Waste { get; init; } = [];
        public List<List<(Seme Seme, Valore Valore, bool IsFaceUp)>> Foundations { get; init; } = [];
        public List<List<(Seme Seme, Valore Valore, bool IsFaceUp)>> Tableaus { get; init; } = [];
    }
}