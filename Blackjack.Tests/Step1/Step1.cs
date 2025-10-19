using Blackjack.Core;
using Xunit;

namespace Blackjack.Tests.Step1
{

    public class Step1
    {
        [Fact]
        public void Should_Value_Two_When_Card_Displays_Two()
        {
            ICard card = new Card("2");

            Assert.Equal(2, card.Points);
        }

        [Fact]
        public void Should_Value_Seven_When_Card_Displays_Two()
        {
            ICard card = new Card("7");

            Assert.Equal(7, card.Points);
        }

        [Fact]
        public void Should_Value_Ten_When_Card_Displays_Two()
        {
            ICard card = new Card("10");

            Assert.Equal(10, card.Points);
        }

        [Fact]
        public void Should_Value_Ten_When_Card_Displays_Jack()
        {
            ICard card = new Card("J");

            Assert.Equal(10, card.Points);
        }

        [Fact]
        public void Should_Value_Ten_When_Card_Displays_Queen()
        {
            ICard card = new Card("Q");

            Assert.Equal(10, card.Points);
        }

        [Fact]
        public void Should_Value_Ten_When_Card_Displays_King()
        {
            ICard card = new Card("K");

            Assert.Equal(10, card.Points);
        }

        [Fact]
        public void Should_Value_Eleven_When_Card_Displays_Ace()
        {
            ICard card = new Card("A");

            Assert.Equal(11, card.Points);
        }
    }
}
