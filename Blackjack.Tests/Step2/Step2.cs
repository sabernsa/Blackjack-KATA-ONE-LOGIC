using Blackjack.Core;
using Xunit;

namespace Blackjack.Tests.Step2
{
    public class Step2
    {
        [Fact]
        public void Should_Have_Four_Points_When_Cards_Are_Two_And_Two()
        {
            ICard firstCard = new Card("2");
            ICard secondCard = new Card("2");
            IHand hand = new Hand(firstCard, secondCard);

            Assert.Equal(4, hand.Points);
        }

        [Fact]
        public void Should_Have_Fourteen_Points_When_Cards_Are_Eight_And_Six()
        {
            ICard firstCard = new Card("8");
            ICard secondCard = new Card("6");
            IHand hand = new Hand(firstCard, secondCard);

            Assert.Equal(14, hand.Points);
        }

        [Fact]
        public void Should_Have_Nineteen_Points_When_Cards_Are_Eight_And_Six_And_Five()
        {
            ICard firstCard = new Card("8");
            ICard secondCard = new Card("6");
            ICard thirdCard = new Card("5");
            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);

            Assert.Equal(19, hand.Points);
        }

        [Fact]
        public void Should_Have_Seventeen_Points_When_Cards_Are_Four_And_Five_And_Two_And_Six()
        {
            ICard firstCard = new Card("4");
            ICard secondCard = new Card("5");
            ICard thirdCard = new Card("2");
            ICard fourthCard = new Card("6");

            IHand hand = new Hand(firstCard, secondCard);

            hand.AddCard(thirdCard);
            hand.AddCard(fourthCard);

            Assert.Equal(17, hand.Points);
        }
    }
}
