using System.Collections.Generic;
using System.Linq;

public static class Win
{
    public static bool IsWinningHand(List<TileData> hand)
    {
        var sorted = hand.OrderBy(t => t.suit).ThenBy(t => t.number).ToList();
        return CheckAllPairCombinations(sorted);
    }

    static bool CheckAllPairCombinations(List<TileData> tiles)
    {
        return true;
    }

    static bool CanFormMelds(List<TileData> tiles)
    {
        return true;
    }

}
