using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileData {
    public int number; // 0 indicates wind or dragon;
    public TileType suit;
    public WindDirection wind;
    public DragonColor color;
    public Sprite material;


    public bool honor()
    {
        return suit == TileType.Wind || suit == TileType.Dragon;
    }

    public bool terminal()
    {
        return !honor() && (number == 1 || number == 9);
    }

    public string GetID()
    {
        if (suit == TileType.Wind) return "Wind_" + wind.ToString();
        if (suit == TileType.Dragon) return "Dragon_" + color.ToString();
        return suit.ToString() + "_" + number.ToString();
    }
}

public enum TileType {
    Sou,
    Man,
    Pin,
    Wind,
    Dragon
}

public enum WindDirection {
    none,
    north,
    south,
    east,
    west
}

public enum DragonColor {
    none,
    red,
    green,
    white
}
