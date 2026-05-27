using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class GameSceneManager : MonoBehaviour
{
    public Transform discardArea;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI turnText;

    public Transform playerHandArea;
    public Transform cpuLeftHandArea;
    public Transform cpuTopHandArea;
    public Transform cpuRightHandArea;

    public GameObject tilePrefab;

    private List<TileData> playerHand = new List<TileData>();
    private List<TileData> cpuLeftHand = new List<TileData>();
    private List<TileData> cpuTopHand = new List<TileData>();
    private List<TileData> cpuRightHand = new List<TileData>();

    private bool hasDrawnTile = false;
    private int currentPlayer = 0;
    // 0 = Player, 1 = CPU Left, 2 = CPU Top, 3 = CPU Right

    void Start()
    {
        UpdateTurnUI();
        Deal();
    }

    void Deal()
    {
        for (int i = 0; i < 13; i++)
        {
            // Player
            TileData playerTile = Wall.instance.Draw();
            if (playerTile != null)
            {
                playerHand.Add(playerTile);
                GameObject tileGO = Instantiate(tilePrefab, playerHandArea);
                tileGO.GetComponent<Image>().sprite = playerTile.material;
                tileGO.GetComponent<TileSelectData>().tileData = playerTile;
            }
            // CPU Left
            TileData cpuLeftTile = Wall.instance.Draw();
            if (cpuLeftTile != null){
                cpuLeftHand.Add(cpuLeftTile);
                GameObject tileGO = Instantiate(tilePrefab, cpuLeftHandArea);
                tileGO.GetComponent<Image>().sprite = cpuLeftTile.material;
                tileGO.GetComponent<TileSelectData>().tileData = cpuLeftTile;
            }
            // CPU Top
            TileData cpuTopTile = Wall.instance.Draw();
            if (cpuTopTile != null){
                cpuTopHand.Add(cpuTopTile);
                GameObject tileGO = Instantiate(tilePrefab, cpuTopHandArea);
                tileGO.GetComponent<Image>().sprite = cpuTopTile.material;
                tileGO.GetComponent<TileSelectData>().tileData = cpuTopTile;
            }
            // CPU Right
            TileData cpuRightTile = Wall.instance.Draw();
            if (cpuRightTile != null){
                cpuRightHand.Add(cpuRightTile);
                GameObject tileGO = Instantiate(tilePrefab, cpuRightHandArea);
                tileGO.GetComponent<Image>().sprite = cpuRightTile.material;
                tileGO.GetComponent<TileSelectData>().tileData = cpuRightTile;
            }
        }
    }

    public void DiscardSelectedTile()
    {
        if (currentPlayer != 0)
        {
            statusText.text = "Wait for your turn.";
            return;
        }

        if (TileSelect.currentlySelected == null)
        {
            statusText.text = "Select a tile first.";
            return;
        }

        GameObject selectedTile = TileSelect.currentlySelected.gameObject;

        TileSelect.currentlySelected.Deselect();

        selectedTile.transform.SetParent(discardArea, false);
        selectedTile.transform.localPosition = Vector3.zero;

        statusText.text = "Tile discarded.";
        hasDrawnTile = false;

        NextTurn();
    }

    public void DrawTile()
    {
        if (currentPlayer != 0)
        {
            statusText.text = "Wait for your turn.";
            return;
        }

        if (hasDrawnTile)
        {
            statusText.text = "Discard a tile first.";
            return;
        }

        TileData drawnTile = Wall.instance.Draw();

        if (drawnTile == null)
        {
            statusText.text = "Wall is empty!";
            return;
        }
        playerHand.Add(drawnTile);

        GameObject tileGO = Instantiate(tilePrefab, playerHandArea);
        tileGO.GetComponent<Image>().sprite = drawnTile.material;
        tileGO.GetComponent<TileSelectData>().tileData = drawnTile;

        //Instantiate(tilePrefab, playerHandArea);

        statusText.text = "Tile drawn.";
        hasDrawnTile = true;
    }

    public void CheckWin()
    {
        if (playerHand == null)
        {
            statusText.text = "Player hand not connected.";
            return;
        }

        int tileCount = playerHand.playerHand.Count;

        if (tileCount == 14)
        {
            statusText.text = "Checking hand... win logic coming next.";

            if (Win.IsWinningHand(playerHand)){
                statusText.text = "You win!";
            }
            else{
                statusText.text = "Not a winning hand yet.";
            }
        }
        else
        {
            statusText.text = "You need 14 tiles to check for a win.";
        }
    }

    public void NextTurn()
    {
        currentPlayer++;

        if (currentPlayer > 3)
        {
            currentPlayer = 0;
        }

        UpdateTurnUI();

        if (currentPlayer != 0)
        {
            Invoke(nameof(CPUTurn), 1.5f);
        }
    }

    private void UpdateTurnUI()
    {
        if (currentPlayer == 0)
        {
            turnText.text = "Your Turn";
        }
        else if (currentPlayer == 1)
        {
            turnText.text = "CPU Left Turn";
        }
        else if (currentPlayer == 2)
        {
            turnText.text = "CPU Top Turn";
        }
        else if (currentPlayer == 3)
        {
            turnText.text = "CPU Right Turn";
        }
    }

    private void CPUTurn()
    {
        Transform cpuArea;

        if (currentPlayer == 1)
        {
            cpuArea = cpuLeftHandArea;
        }
        else if (currentPlayer == 2)
        {
            cpuArea = cpuTopHandArea;
        }
        else
        {
            cpuArea = cpuRightHandArea;
        }

        if (Wall.instance.TilesRemaining() == 0)
        {
            statusText.text = "Draw! Wall is empty.";
            return;
        }

        TileData drawnTile = Wall.instance.Draw();
        if (drawnTile != null){
            GameObject tileGO = Instantiate(tilePrefab, cpuArea);
            tileGO.GetComponent<Image>().sprite = drawnTile.material;
            tileGO.GetComponent<TileSelectData>().tileData = drawnTile;
        }
        if (cpuArea.childCount > 0)
        {
            int randomIndex = Random.Range(0, cpuArea.childCount);
            Destroy(cpuArea.GetChild(randomIndex).gameObject);
        }

        statusText.text = $"{turnText.text} discarded a tile.";
        NextTurn();
    }
}