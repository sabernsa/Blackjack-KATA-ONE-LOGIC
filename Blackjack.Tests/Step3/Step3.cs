using Blackjack.Core;
using Xunit;

namespace Blackjack.Tests.Step3
{
    public class Step3
    {
        [Fact]
        public void Should_Have_Blackjack_When_Cards_Are_Ace_And_Ten()
        {
            ICard firstCard = new Card("A");
            ICard secondCard = new Card("10");
            IHand hand = new Hand(firstCard, secondCard);

            Assert.Equal(21, hand.Points);
            Assert.True(hand.IsBlackjack);
            Assert.False(hand.IsBusted);
        }

        [Fact]
        public void Should_Not_Have_Blackjack_When_Cards_Are_Ace_And_Six_And_Four()
        {
            ICard firstCard = new Card("A");
            ICard secondCard = new Card("6");
            ICard thirdCard = new Card("4");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);

            Assert.Equal(21, hand.Points);
            Assert.False(hand.IsBlackjack);
            Assert.False(hand.IsBusted);
        }

        [Fact]
        public void Should_Not_Have_Blackjack_When_Cards_Are_Ace_And_Eight()
        {
            ICard firstCard = new Card("A");
            ICard secondCard = new Card("8");
            IHand hand = new Hand(firstCard, secondCard);

            Assert.Equal(19, hand.Points);
            Assert.False(hand.IsBlackjack);
            Assert.False(hand.IsBusted);
        }

        [Fact]
        public void Should_Be_Busted_When_Score_Goes_Above_21()
        {
            ICard firstCard = new Card("10");
            ICard secondCard = new Card("10");
            ICard thirdCard = new Card("2");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);
            Assert.False(hand.IsBlackjack);
            Assert.True(hand.IsBusted);
        }
    }
}
