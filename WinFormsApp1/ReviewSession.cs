using System.ComponentModel;

namespace WinFormsApp1
{
    internal sealed class ReviewSession
    {
        private readonly List<Card> deck;
        private List<Card> round;
        private int currentIndex;

        public ReviewSession(IEnumerable<VocabularyWord> words)
        {
            deck = words.Select(word => new Card(word)).ToList();
            round = deck;
        }

        public int Count => round.Count;
        public int Position => Count == 0 ? 0 : currentIndex + 1;
        public int KnownCount => round.Count(card => card.Known == true);
        public bool IsFinished => Count > 0 && round.All(card => card.Known.HasValue);
        public VocabularyWord? CurrentWord => CurrentCard?.Word;
        public bool? CurrentAnswer => CurrentCard?.Known;

        private Card? CurrentCard => Count == 0 ? null : round[currentIndex];

        public void Move(int offset)
        {
            currentIndex = Math.Clamp(currentIndex + offset, 0, Math.Max(0, Count - 1));
        }

        public void Mark(bool known)
        {
            if (CurrentCard is not { } card)
            {
                return;
            }

            card.Known = known;
            for (int offset = 1; offset < Count; offset++)
            {
                int nextIndex = (currentIndex + offset) % Count;
                if (!round[nextIndex].Known.HasValue)
                {
                    currentIndex = nextIndex;
                    break;
                }
            }
        }

        public void Restart()
        {
            StartRound(deck);
        }

        public void RetryMissed()
        {
            StartRound(round.Where(card => card.Known == false).ToList());
        }

        public void UpdateDeck(IList<VocabularyWord> words, ListChangedEventArgs change)
        {
            Card? currentCard = CurrentCard;
            int index = change.NewIndex;
            switch (change.ListChangedType)
            {
                case ListChangedType.ItemAdded:
                    deck.Insert(index, new Card(words[index]));
                    break;
                case ListChangedType.ItemChanged:
                    if (deck[index].Word != words[index])
                    {
                        deck[index].Word = words[index];
                        deck[index].Known = null;
                    }
                    break;
                case ListChangedType.ItemDeleted:
                    if (round != deck)
                    {
                        round.Remove(deck[index]);
                    }
                    deck.RemoveAt(index);
                    break;
                case ListChangedType.Reset:
                    deck.Clear();
                    deck.AddRange(words.Select(word => new Card(word)));
                    Restart();
                    return;
                default:
                    return;
            }

            if (Count == 0)
            {
                Restart();
                return;
            }

            int retainedIndex = currentCard is null ? -1 : round.IndexOf(currentCard);
            currentIndex = retainedIndex >= 0 ? retainedIndex : Math.Min(currentIndex, Count - 1);
        }

        private void StartRound(List<Card> cards)
        {
            round = cards;
            currentIndex = 0;
            foreach (Card card in round)
            {
                card.Known = null;
            }
        }

        private sealed class Card(VocabularyWord word)
        {
            public VocabularyWord Word { get; set; } = word;
            public bool? Known { get; set; }
        }
    }
}
