using System.Collections.Generic;
using UnityEngine;

public static class Claim
{
    // ── Match helpers ─────────────────────────────────────────────

    public static bool TilesMatch(TileData a, TileData b)
    {
        if (a.suit != b.suit) return false;
        if (a.honor()) return a.GetID() == b.GetID(); // winds/dragons match by ID
        return a.number == b.number;
    }

    public static bool HasTile(List<TileData> hand, int number, TileType suit)
    {
        foreach (TileData t in hand)
            if (t.suit == suit && t.number == number) return true;
        return false;
    }

    // ── Pon ───────────────────────────────────────────────────────

    public static bool CanPon(List<TileData> hand, TileData discard)
    {
        int count = 0;
        foreach (TileData t in hand)
            if (TilesMatch(t, discard)) count++;
        return count >= 2;
    }

    // Removes 2 matching tiles from hand in-place, returns them
    public static List<TileData> RemovePonPair(List<TileData> hand, TileData discard)
    {
        List<TileData> removed = new List<TileData>();
        foreach (TileData t in new List<TileData>(hand))
        {
            if (removed.Count >= 2) break;
            if (TilesMatch(t, discard))
            {
                removed.Add(t);
                hand.Remove(t);
            }
        }
        return removed;
    }

    // ── Chi ───────────────────────────────────────────────────────

    // Chi is only valid on number tiles (not honors), and only by the
    // player seated immediately LEFT of the discarder.
    public static bool CanChi(List<TileData> hand, TileData discard, bool isLeftOfDiscarder)
    {
        if (!isLeftOfDiscarder) return false;
        if (discard.honor())    return false; // no chi on winds/dragons

        int v = discard.number;
        TileType s = discard.suit;

        return (HasTile(hand, v - 2, s) && HasTile(hand, v - 1, s))
            || (HasTile(hand, v - 1, s) && HasTile(hand, v + 1, s))
            || (HasTile(hand, v + 1, s) && HasTile(hand, v + 2, s));
    }

    // Returns the first valid pair of hand tiles that complete a chi with discard.
    // Returns (null, null) if none found.
    public static (TileData, TileData) FindChiPair(List<TileData> hand, TileData discard)
    {
        int v = discard.number;
        TileType s = discard.suit;

        (int, int)[] patterns = { (v - 2, v - 1), (v - 1, v + 1), (v + 1, v + 2) };

        foreach (var (a, b) in patterns)
        {
            TileData tA = hand.Find(t => t.suit == s && t.number == a);
            TileData tB = hand.Find(t => t.suit == s && t.number == b);
            if (tA != null && tB != null) return (tA, tB);
        }

        return (null, null);
    }

    // ── CPU decision ──────────────────────────────────────────────

    // Placeholder — always claims if it can.
    // Swap in shanten comparison here later for smart decisions.
    public static bool ShouldCPUClaim(List<TileData> hand, TileData discard, string claimType)
    {
        return true;
    }
}