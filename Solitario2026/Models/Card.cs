using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Solitario2026.Models
{
    public class Card : INotifyPropertyChanged
    {
        public Seme Seme { get; }
        public Valore Valore { get; }
        private bool isFaceUp;
        public bool IsFaceUp
        {
            get => isFaceUp;
            set
            {
                if (isFaceUp != value)
                {
                    isFaceUp = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ImagePath));
                }
            }
        }
        public bool IsRed => Seme == Seme.Cuori || Seme == Seme.Quadri;
        public string ImagePath
        {
            get
            {
                if (!IsFaceUp)
                    return CardBackProvider.IsRed ? "/Images/b2fv.png" : "/Images/b1fv.png";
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
            isFaceUp = false;
            CardBackProvider.BackChanged += (s, e) => OnPropertyChanged(nameof(ImagePath));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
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