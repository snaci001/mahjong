using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TileData", menuName = "Tiles/TileData")]
public class TileData : ScriptableObject {
    public int number; // 0 indicates wind or dragon;
    public TileType suit;
    public WindDirection wind;
    public DragonColor color;
    public Sprite material;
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