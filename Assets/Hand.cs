using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hand : MonoBehaviour
{
    public List<TileData> playerHand = new List<TileData>();
    public Transform handArea;
    public GameObject tilePrefab;

    public void AddTile(TileData tile)
    {
        playerHand.Add(tile);
        if (handArea != null) SpawnTileUI(tile);
    }

    public void RemoveTile(TileData tile)
    {
        playerHand.Remove(tile);
    }

    void SpawnTileUI(TileData tile)
    {
        var go = Instantiate(tilePrefab, handArea);
        go.GetComponent<Image>().sprite = tile.material;

        // Link TileSelect to this tile data
        go.GetComponent<TileSelectData>().tileData = tile;
    }

    /*public bool CheckWin(){
        return WinChecker.IsWinningHand(playerHand);
    }*/

}