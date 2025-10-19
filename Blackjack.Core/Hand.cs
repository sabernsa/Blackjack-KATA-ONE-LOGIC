using System;

namespace Blackjack.Core
{
    public class Hand : IHand
    {
        private readonly List<ICard> cards;

        public Hand(ICard firstCard, ICard secondCard)
        {
            ArgumentNullException.ThrowIfNull(firstCard);
            ArgumentNullException.ThrowIfNull(secondCard);
            cards = new List<ICard> { firstCard, secondCard };
        }

        public void AddCard(ICard card)
        {
            ArgumentNullException.ThrowIfNull(card);
            cards.Add(card);
        }

        public int Points
        {
            get
            {
                var total = 0;
                var aceCount=0;
                foreach (var card in cards)
                {
                    total += card.Points;
                    if (card.IsAce)
                    {
                        aceCount++;
                    }
                }
                if (total <= 21) return total;
                while (total > 21 && aceCount > 0)
                {
                    total -= 10;
                    aceCount--;
                }
                return total;
            }
        }

        public bool IsBusted
        {
            get
            {
                return Points > 21;
            }
        }

        public bool IsBlackjack
        {
            get
            {
                return Points == 21 && cards.Count == 2;
            }
        }
    }
}
