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
        var totalCards = _config.Rows * _config.Columns;
    
        if (totalCards % 2 != 0) 
        {
            Debug.LogError("Match Game Error: Total cards must be even!");
            totalCards--; 
        }

        var pairsNeeded = totalCards / 2;
        List<CardData> deck = new();

        for (var i = 0; i < pairsNeeded; i++)
        {
            var spriteIndex = i % _config.CardIcons.Count;
        
            var icon = _config.CardIcons[spriteIndex];

            deck.Add(new CardData { TypeId = spriteIndex, Icon = icon });
            deck.Add(new CardData { TypeId = spriteIndex, Icon = icon });
        }

        var rng = new System.Random();
        var n = deck.Count;
        while (n > 1)
        {
            n--;
            var k = rng.Next(n + 1);
            (deck[k], deck[n]) = (deck[n], deck[k]); 
        }

        return deck;
    }
}