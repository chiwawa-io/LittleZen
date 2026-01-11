using System.Collections.Generic;
using System.Linq;

public class DurakLogic 
{
    public CardModel ChooseAttack(List<CardModel> hand, CardSuit trumpSuit)
    {
        var weakCard = hand
            .Where(u => u.Suit != trumpSuit)
            .OrderBy(u => u.Rank)
            .FirstOrDefault();    
            
        if (weakCard != null) return weakCard;

        return hand
            .OrderBy(u => u.Rank)
            .FirstOrDefault();
    }

    public CardModel DefendAttack(List<CardModel> hand, CardSuit trumpSuit, CardModel attackCard)
    {
        if (attackCard.Suit != trumpSuit)
        {
            var sameSuitDefense = hand
                .Where(u => u.Suit == attackCard.Suit && u.Rank > attackCard.Rank)
                .OrderBy(u => u.Rank) 
                .FirstOrDefault();

            if (sameSuitDefense != null) return sameSuitDefense;

            var trumpDefense = hand
                .Where(u => u.Suit == trumpSuit)
                .OrderBy(u => u.Rank) 
                .FirstOrDefault();

            return trumpDefense;
        }
        
        return hand
            .Where(u => u.Suit == trumpSuit && u.Rank > attackCard.Rank)
            .OrderBy(u => u.Rank)
            .FirstOrDefault();
    }
}
