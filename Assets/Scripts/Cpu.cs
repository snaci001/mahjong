using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Cpu : MonoBehaviour
{
    public Hand cpu_hand;

    public TileData CpuDiscard()
    {
        TileData low = null;
        int lowScore = 1000000;
        foreach (var tile in cpu_hand.hand)
        {
            int score = Cpu_Calculation(tile, cpu_hand.hand);
            if (score < lowScore)
            {
                lowScore = score;
                low = tile;
            }
        }

        return low;
    }

    int Cpu_Calculation(TileData tile, List<TileData> tiles)
    {
        int s = 0;
        foreach (var t in tiles)
        {
            if (t != tile)
            {
                if (t.suit == tile.suit)
                {
                    int difference = Mathf.Abs(t.number - tile.number);
                    if (difference == 0) s += 3;  // pon
                    else if (difference == 1) s += 2;  // chi
                    else if (difference == 2) s += 1;
                }
            }
        }
        return s;
    }
}