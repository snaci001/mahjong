using System.Collections.Generic;
using System.Linq;

public static class Win
{
    public static bool IsWinningHand(List<TileData> hand)
    {
        var handSorted = hand.OrderBy(t => t.suit).ThenBy(t => t.number).ToList();
        return CheckPair(handSorted);
    }

    // check for pair first, then try and sort out remaining tiles
    static bool CheckPair(List<TileData> tiles)
    {

        for (int i = 0; i < tiles.Count - 1; i++)
        {
            if (tiles[i].GetID() == tiles[i].GetID())
            {
                var handSortedWithoutPair = new List<TileData>(tiles);
                handSortedWithoutPair.RemoveAt(i+1);
                handSortedWithoutPair.RemoveAt(i);

                if (CheckMelds(handSortedWithoutPair))
                {
                    return true;
                }
            }
        }
        return false;
    }

    static bool CheckMelds(List<TileData> tiles)
    {

        if (tiles.Count == 0) return true;

        var first = tiles[0];
        // check for pon
        if (tiles.Count >= 3 && tiles[1].GetID() == first.GetID() && tiles[2].GetID() == first.GetID())
        {
            var removedPon = new List<TileData>(tiles);
            removedPon.RemoveAt(0);
            removedPon.RemoveAt(0);
            removedPon.RemoveAt(0);
            if (CheckMelds(removedPon))
            {
                return true;
            } 
        }

        if (!first.honor())
        {
            var second  = tiles.FirstOrDefault(t => t.suit == first.suit && t.number == first.number + 1);
            var third = tiles.FirstOrDefault(t => t.suit == first.suit && t.number == first.number + 2);

            if (second != null && third != null)
            {
                var removedChi = new List<TileData>(tiles);
                removedChi.Remove(first);
                removedChi.Remove(second);
                removedChi.Remove(third);
                if (CheckMelds(removedChi))
                {
                    return true;
                }
            }
        }
        return false;
    }

}
