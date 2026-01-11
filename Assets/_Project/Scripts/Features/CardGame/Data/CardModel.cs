using System;

[Serializable]
public class CardModel
{
    public CardSuit Suit;
    public CardRank Rank;

    public CardModel(CardSuit suit, CardRank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    public override string ToString() => $"{Rank} of {Suit}";
}