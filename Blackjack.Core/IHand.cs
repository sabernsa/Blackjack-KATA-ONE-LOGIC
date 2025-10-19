namespace Blackjack.Core
{
    public interface IHand
    {
        int Points { get; }

        bool IsBusted { get; }

        bool IsBlackjack { get; }

        void AddCard(ICard card);
    }
}
