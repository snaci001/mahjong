using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private static Random rng = new Random();
    public List<TileData> deck = new List<TileData>();
    public TileData[] tileDeck;
    void Start()
    {
        createDeck();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void createDeck()
    {
        deck.Clear();
        foreach (TileData td in Tiles)
        {
            for (int i = 0; i < 4; i++)
            {
                deck.add(td);
            }
        }
        tileDeck = deck.ToArray();
        shuffle();
    }

    void shuffle()
    {
        int size = deck.Count;
        while (size > 1)
        {
            size--;
            int k = rng.Next(size + 1);
            TileData value = tileDeck[k];
            tileDeck[k] = tileDeck[size];
            tileDeck[size] = value;
        }
    }
}
