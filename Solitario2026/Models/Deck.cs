namespace Solitario2026.Models
{
    // Represents a deck of playing cards
    public class Deck
    {
        // The list of cards in the deck
        public List<Card> Cards { get; }

        private readonly Random random = new Random();

        public Deck()
        {
            Cards = new List<Card>();
            CreateDeck();
        }

        private void CreateDeck()
        {
            foreach (Seme suit in Enum.GetValues(typeof(Seme)))
            {
                foreach (Valore value in Enum.GetValues(typeof(Valore)))
                {
                    Cards.Add(new Card(suit, value));
                }
            }
        }

        // Shuffles the deck using the Fisher-Yates algorithm
        public void Shuffle()
        {
            int n = Cards.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                Card temp = Cards[i];
                Cards[i] = Cards[j];
                Cards[j] = temp;
            }
        }
    }
}
