namespace Blackjack.Core
{
    public class Card : ICard
    {
        public string Value { get; private set; }
        public bool IsAce => Value.Equals("A", StringComparison.OrdinalIgnoreCase);
        public Card(string value)
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Card value cannot be null or empty.", nameof(value));
            }
            Value = value;
        }

        public int Points
        {
            get
            {
                if (int.TryParse(Value, out int cardValue))
                {
                    return cardValue;
                }
                return (Value?.ToUpperInvariant()) switch
                {
                    "J" or "Q" or "K" => 10,
                    "A" => 11,
                    _ => throw new ArgumentException($"Invalid card value: {Value}"),
                };
            }
        }
    }
}
