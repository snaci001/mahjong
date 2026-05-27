using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{
    public static Wall instance;

    public WallDisplay wallDisplay;
    public Sprite[] tileSprites;

    private List<TileData> wall = new List<TileData>();

    void Awake()
    {
        instance = this;
        Build();
        ShuffleDeck();
    }

    Sprite GetTileSprite(int index)
    {
        if (tileSprites != null && index >= 0 && index < tileSprites.Length)
        {
            return tileSprites[index];
        }

        return null;
    }

    void Build()
    {
        wall.Clear();
        int index = 0;

        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j < 4; j++)
                wall.Add(new TileData { number = i, suit = TileType.Man, wind = WindDirection.none, color = DragonColor.none, material = GetTileSprite(index) });
            index++;
        }

        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j < 4; j++)
                wall.Add(new TileData { number = i, suit = TileType.Pin, wind = WindDirection.none, color = DragonColor.none, material = GetTileSprite(index) });
            index++;
        }

        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j < 4; j++)
                wall.Add(new TileData { number = i, suit = TileType.Sou, wind = WindDirection.none, color = DragonColor.none, material = GetTileSprite(index) });
            index++;
        }

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Wind, wind = WindDirection.north, color = DragonColor.none, material = GetTileSprite(index) });
        index++;

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Wind, wind = WindDirection.south, color = DragonColor.none, material = GetTileSprite(index) });
        index++;

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Wind, wind = WindDirection.east, color = DragonColor.none, material = GetTileSprite(index) });
        index++;

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Wind, wind = WindDirection.west, color = DragonColor.none, material = GetTileSprite(index) });
        index++;

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Dragon, wind = WindDirection.none, color = DragonColor.red, material = GetTileSprite(index) });
        index++;

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Dragon, wind = WindDirection.none, color = DragonColor.green, material = GetTileSprite(index) });
        index++;

        for (int j = 0; j < 4; j++)
            wall.Add(new TileData { number = 0, suit = TileType.Dragon, wind = WindDirection.none, color = DragonColor.white, material = GetTileSprite(index) });
    }

    void ShuffleDeck()
    {
        for (int i = wall.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (wall[i], wall[j]) = (wall[j], wall[i]);
        }
    }

    public TileData Draw()
    {
        if (wall.Count == 0) return null;

        var tile = wall[0];
        wall.RemoveAt(0);

        if (wallDisplay != null)
        {
            wallDisplay.RemoveTopTile();
        }

        return tile;
    }

    public int TilesRemaining()
    {
        return wall.Count;
    }
}