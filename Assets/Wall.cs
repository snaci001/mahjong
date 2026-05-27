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

    void Build()
    {
        wall.Clear();
        int index = 0;
        // man tiles
        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = i, suit = TileType.Man, wind = WindDirection.none, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // pin tiles
        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = i, suit = TileType.Pin, wind = WindDirection.none, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // sou tiles
        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = i, suit = TileType.Sou, wind = WindDirection.none, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // north tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Wind, wind = WindDirection.north, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // south tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Wind, wind = WindDirection.south, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // east tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Wind, wind = WindDirection.east, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // west tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Wind, wind = WindDirection.west, color = DragonColor.none, material = tileSprites[index]});
            }
            index++;
        }
        // red dragon tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Dragon, wind = WindDirection.none, color = DragonColor.red, material = tileSprites[index]});
            }
            index++;
        }
        // green dragon tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Dragon, wind = WindDirection.none, color = DragonColor.green, material = tileSprites[index]});
            }
            index++;
        }
        // white dragon tiles
        for (int i = 1; i <= 1; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                wall.Add(new TileData {number = 0, suit = TileType.Dragon, wind = WindDirection.none, color = DragonColor.white, material = tileSprites[index]});
            }
            index++;
        }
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
        wallDisplay.RemoveTopTile();
        return tile;
    }

    public int TilesRemaining() {
        return wall.Count;
    }
}