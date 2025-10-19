using Blackjack.Core;
using Xunit;

namespace Blackjack.Tests.Step4
{
    public class Step4
    {
        [Fact]
        public void Should_Have_Fifteen_When_Cards_Are_Ten_And_Four_And_Ace()
        {
            ICard firstCard = new Card("10");
            ICard secondCard = new Card("4");
            ICard thirdCard = new Card("A");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);

            Assert.Equal(15, hand.Points);
            Assert.False(hand.IsBusted);
        }

        [Fact]
        public void Should_Have_Twenty_Two_And_Busted_When_Cards_Are_Ten_And_Four_And_Seven_And_Ace()
        {
            ICard firstCard = new Card("10");
            ICard secondCard = new Card("4");
            ICard thirdCard = new Card("7");
            ICard fourthCard = new Card("A");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);
            hand.AddCard(fourthCard);

            Assert.Equal(22, hand.Points);
            Assert.True(hand.IsBusted);
        }

        [Fact]
        public void Should_Have_Thirteen_When_Cards_Are_Ace_And_Ace_And_Ace()
        {
            ICard firstCard = new Card("A");
            ICard secondCard = new Card("A");
            ICard thirdCard = new Card("A");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);

            Assert.Equal(13, hand.Points);
            Assert.False(hand.IsBusted);
        }

        [Fact]
        public void Should_Have_Fourteen_When_Cards_Are_All_Aces()
        {
            ICard firstCard = new Card("A");
            ICard secondCard = new Card("A");
            ICard thirdCard = new Card("A");
            ICard lastCard = new Card("A");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);
            hand.AddCard(lastCard);

            Assert.Equal(14, hand.Points);
            Assert.False(hand.IsBusted);
        }
    }
}
