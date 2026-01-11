using System.Collections.Generic;
using UnityEngine;

public class MatchBoardGenerator
{
    private readonly MatchGameConfig _config;

    public MatchBoardGenerator(MatchGameConfig config)
    {
        _config = config;
    }

    public struct CardData
    {
        public int TypeId; 
        public Sprite Icon;
    }

    public List<CardData> GenerateBoard()
    {
        int totalCards = _config.Rows * _config.Columns;
        
        if (totalCards % 2 != 0) 
        {
            Debug.LogError("Match Game Error: Total cards must be even!");
            totalCards--; 
        }

        int pairsNeeded = totalCards / 2;
        List<CardData> deck = new List<CardData>();

        for (int i = 0; i < pairsNeeded; i++)
        {
            Sprite icon = _config.CardIcons[i % _config.CardIcons.Count];

            deck.Add(new CardData { TypeId = i, Icon = icon });
            deck.Add(new CardData { TypeId = i, Icon = icon });
        }

        var rng = new System.Random();
        int n = deck.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (deck[k], deck[n]) = (deck[n], deck[k]); 
        }

        return deck;
    }
}