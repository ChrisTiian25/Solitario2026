using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Solitario2026.Models
{
    public class Card : INotifyPropertyChanged
    {
        // The suit of the card
        public Seme Seme { get; }

        // The value of the card
        public Valore Valore { get; }

        private bool isFaceUp;
        // True if the card is face up
        public bool IsFaceUp
        {
            get => isFaceUp;
            set
            {
                if (isFaceUp != value)
                {
                    isFaceUp = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ImagePath)); // ImagePath depends on IsFaceUp
                }
            }
        }

        // True if the card is red (hearts or diamonds)
        public bool IsRed => Seme == Seme.Cuori || Seme == Seme.Quadri;

        // Path to the image representing the card
        public string ImagePath
        {
            get
            {
                if (!IsFaceUp)
                {
                    return CardBackProvider.IsRed ? "/Images/b2fv.png" : "/Images/b1fv.png";
                }

                int suitNumber = Seme switch
                {
                    Seme.Cuori => 1,
                    Seme.Quadri => 2,
                    Seme.Fiori => 3,
                    Seme.Picche => 4,
                    _ => 1
                };

                int valueNumber = (int)Valore;
                return $"/Images/{valueNumber}_{suitNumber}.png";
            }
        }

        public Card(Seme seme, Valore valore)
        {
            Seme = seme;
            Valore = valore;
            isFaceUp = false; // By default, cards are created face down

            // Aggiorna ImagePath quando cambia il retro globale
            CardBackProvider.BackChanged += (s, e) => OnPropertyChanged(nameof(ImagePath));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // Provider globale per il retro carta, notifica tutti i bindings al cambio
    public static class CardBackProvider
    {
        private static bool _isRed = false;
        public static bool IsRed
        {
            get => _isRed;
            set
            {
                _isRed = value;
                BackChanged?.Invoke(null, EventArgs.Empty);
            }
        }
        public static event EventHandler? BackChanged;
    }
}