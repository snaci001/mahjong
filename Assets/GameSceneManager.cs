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

    private int currentPlayer = 0;

    void Start()
    {
        UpdateTurnUI();
        Deal();
    }

    void SetTileUI(GameObject tileGO, TileData tile)
    {
        Image img = tileGO.GetComponent<Image>();
        if (img != null) img.sprite = tile.material;

        TileSelectData data = tileGO.GetComponent<TileSelectData>();
        if (data != null) data.tileData = tile;
    }

    void FormatPlayerTile(GameObject tileGO)
    {
        RectTransform rt = tileGO.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.localScale = new Vector3(1.7f, 1.7f, 1f);
            rt.localRotation = Quaternion.identity;
        }
    }

    void FormatCPUTile(GameObject tileGO, int player)
    {
        RectTransform rt = tileGO.GetComponent<RectTransform>();
        if (rt == null) return;

        if (player == 1 || player == 3)
        {
            rt.localScale = new Vector3(1.2f, 1.2f, 1f);
            rt.localRotation = Quaternion.identity;
        }
        else if (player == 2)
        {
            rt.localScale = new Vector3(0.75f, 0.75f, 1f);
            rt.localRotation = Quaternion.identity;
        }
    }

    void PlaceInDiscard(Transform tile)
    {
        tile.SetParent(discardArea, false);
        tile.localScale = Vector3.one;
        tile.localRotation = Quaternion.identity;

        RectTransform rt = tile.GetComponent<RectTransform>();
        if (rt == null) return;

        int discardCount = discardArea.childCount - 1;

        float x = (discardCount % 6) * 75f - 180f;
        float y = -(discardCount / 6) * 90f + 20f;

        rt.anchoredPosition = new Vector2(x, y);
    }

    void Deal()
    {
        for (int i = 0; i < 13; i++)
        {
            TileData playerTile = Wall.instance.Draw();
            if (playerTile != null)
            {
                playerHand.Add(playerTile);
                GameObject tileGO = Instantiate(tilePrefab, playerHandArea, false);
                SetTileUI(tileGO, playerTile);
                FormatPlayerTile(tileGO);
            }

            DealCPUTile(cpuLeftHand, cpuLeftHandArea, 1);
            DealCPUTile(cpuTopHand, cpuTopHandArea, 2);
            DealCPUTile(cpuRightHand, cpuRightHandArea, 3);
        }
    }

    void DealCPUTile(List<TileData> cpuHand, Transform cpuArea, int player)
    {
        TileData cpuTile = Wall.instance.Draw();
        if (cpuTile == null) return;

        cpuHand.Add(cpuTile);

        GameObject tileGO = Instantiate(tilePrefab, cpuArea, false);
        SetTileUI(tileGO, cpuTile);
        FormatCPUTile(tileGO, player);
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

        TileSelectData selectedData = selectedTile.GetComponent<TileSelectData>();
        if (selectedData != null)
            playerHand.Remove(selectedData.tileData);

        TileSelect.currentlySelected.Deselect();

        PlaceInDiscard(selectedTile.transform);

        statusText.text = "Tile discarded.";
        NextTurn();
    }

    public void DrawTile()
    {
        if (currentPlayer != 0)
        {
            statusText.text = "Wait for your turn.";
            return;
        }

        TileData drawnTile = Wall.instance.Draw();

        if (drawnTile == null)
        {
            statusText.text = "Wall is empty!";
            return;
        }

        playerHand.Add(drawnTile);

        GameObject tileGO = Instantiate(tilePrefab, playerHandArea, false);
        SetTileUI(tileGO, drawnTile);
        FormatPlayerTile(tileGO);

        statusText.text = "Tile drawn.";
    }

    public void CheckWin()
    {
        if (playerHand.Count == 14)
        {
            statusText.text = Win.IsWinningHand(playerHand)
                ? "You win!"
                : "Not a winning hand yet.";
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
            currentPlayer = 0;

        UpdateTurnUI();

        if (currentPlayer != 0)
            Invoke(nameof(CPUTurn), 1.5f);
    }

    private void UpdateTurnUI()
    {
        if (currentPlayer == 0)
            turnText.text = "Player Turn";
        else if (currentPlayer == 1)
            turnText.text = "CPU Left Turn";
        else if (currentPlayer == 2)
            turnText.text = "CPU Top Turn";
        else if (currentPlayer == 3)
            turnText.text = "CPU Right Turn";
    }

    private void CPUTurn()
    {
        Transform cpuArea;
        List<TileData> cpuHand;

        if (currentPlayer == 1)
        {
            cpuArea = cpuLeftHandArea;
            cpuHand = cpuLeftHand;
        }
        else if (currentPlayer == 2)
        {
            cpuArea = cpuTopHandArea;
            cpuHand = cpuTopHand;
        }
        else
        {
            cpuArea = cpuRightHandArea;
            cpuHand = cpuRightHand;
        }

        if (Wall.instance.TilesRemaining() == 0)
        {
            statusText.text = "Draw! Wall is empty.";
            return;
        }

        TileData drawnTile = Wall.instance.Draw();

        if (drawnTile != null)
        {
            cpuHand.Add(drawnTile);

            GameObject tileGO = Instantiate(tilePrefab, cpuArea, false);
            SetTileUI(tileGO, drawnTile);
            FormatCPUTile(tileGO, currentPlayer);
        }

        if (cpuArea.childCount > 0)
        {
            int randomIndex = Random.Range(0, cpuArea.childCount);
            Transform discardTile = cpuArea.GetChild(randomIndex);

            TileSelectData discardData = discardTile.GetComponent<TileSelectData>();
            if (discardData != null)
                cpuHand.Remove(discardData.tileData);

            PlaceInDiscard(discardTile);
        }

        statusText.text = $"{turnText.text} discarded a tile.";
        NextTurn();
    }
}