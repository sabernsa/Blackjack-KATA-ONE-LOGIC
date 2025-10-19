namespace Blackjack.Core
{
    public interface ICard
    {
        int Points { get; }
        bool IsAce { get; }
    }
}
 