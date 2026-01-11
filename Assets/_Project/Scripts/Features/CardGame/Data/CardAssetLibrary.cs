using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(menuName = "Configs/CardLibrary")]
public class CardAssetLibrary : ScriptableObject
{
    [System.Serializable]
    public struct CardEntry
    {
        public CardSuit Suit;
        public CardRank Rank;
        public Sprite Sprite;
    }

    public List<CardEntry> Cards;
    public Sprite CardBack;

    public Sprite GetSprite(CardSuit suit, CardRank rank)
    {
        var entry = Cards.FirstOrDefault(x => x.Suit == suit && x.Rank == rank);
        return entry.Sprite;
    }
}