using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
[DefaultExecutionOrder(100)]

public class GameSceneManager : MonoBehaviour
{
    // Populated at runtime by UIBuilder.PopulateGameSceneManager()
    public Transform discardArea;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI turnText;

    public TileData mostRecentDiscard;

    public Transform playerHandArea;
    public Transform cpuLeftHandArea;
    public Transform cpuTopHandArea;
    public Transform cpuRightHandArea;

    // Still assigned via Inspector — the prefab reference is not rebuilt by UIBuilder
    public GameObject tilePrefab;

    private List<TileData> playerHand    = new List<TileData>();
    private List<TileData> cpuLeftHand   = new List<TileData>();
    private List<TileData> cpuTopHand    = new List<TileData>();
    private List<TileData> cpuRightHand  = new List<TileData>();


    private bool waitingForClaim = false;
    private TileData pendingDiscard = null;
    private int discarderPlayer = -1;
    // Add these references (populate in UIBuilder or Inspector)
    public GameObject claimPanel;       // Panel containing the buttons
    public Button ponButton;
    public Button chiButton;
    public Button passButton;
    private int currentPlayer = 0;

    void Start()
    {
        // Wire all UI references from the builder (runs in Awake, so ready by now)
        Debug.Log("GameSceneManager.Start() called");
        Debug.Log("UIBuilder.instance = " + UIBuilder.instance);
        UIBuilder ui = UIBuilder.instance;

        // test

        if (ui == null)
        {
            Debug.LogError("UIBuilder is null! Scene name: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            return;
        }
        
        Debug.Log("drawButton = " + ui.drawButton);
        Debug.Log("discardButton = " + ui.discardButton);
        ui.PopulateGameSceneManager(this);

        ui.drawButton.onClick.AddListener(DrawTile);
        ui.discardButton.onClick.AddListener(DiscardSelectedTile);
        ui.checkWinButton.onClick.AddListener(CheckWin);

        TileSelect.OnSelectionChanged += OnTileSelectionChanged;

        UpdateTurnUI();
        Deal();
        ui.UpdateWallCount(Wall.instance.TilesRemaining());
    }

    void OnDestroy()
    {
        TileSelect.OnSelectionChanged -= OnTileSelectionChanged;
    }

    // Keep DISCARD button in sync with whether a tile is selected
    void OnTileSelectionChanged(bool hasSelection)
    {
        // UIBuilder also subscribes to this; nothing extra needed here
    }

    // ── Tile UI helpers ───────────────────────────────────────────

    void SetTileUI(GameObject tileGO, TileData tile)
    {
        Image img = tileGO.GetComponent<Image>();
        if (img != null) img.sprite = tile.material;

        TileSelectData data = tileGO.GetComponent<TileSelectData>();
        if (data != null) data.tileData = tile;
    }

    // Player tiles: 60x80px — larger since this is the active hand
    void FormatPlayerTile(GameObject tileGO)
    {
        RectTransform rt = tileGO.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.sizeDelta     = new Vector2(60, 80);
        rt.localScale    = Vector3.one;
        rt.localRotation = Quaternion.identity;

        LayoutElement le = tileGO.GetComponent<LayoutElement>() ?? tileGO.AddComponent<LayoutElement>();
        le.preferredWidth  = 60;
        le.preferredHeight = 80;
    }

    // CPU tiles: uniform 40x55px across all three opponents
    void FormatCPUTile(GameObject tileGO, int player)
    {
        RectTransform rt = tileGO.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.sizeDelta     = new Vector2(40, 55);
        rt.localScale    = Vector3.one;
        rt.localRotation = Quaternion.identity;

        LayoutElement le = tileGO.GetComponent<LayoutElement>() ?? tileGO.AddComponent<LayoutElement>();
        le.preferredWidth  = 40;
        le.preferredHeight = 55;
    }

    // Discard reparents into the GridLayoutGroup container.
    // Soft cap at 40 visible tiles (10 cols × 4 rows): older tiles are hidden
    // so the grid never overflows the center panel. Game-logic data is unaffected.
    const int MaxVisibleDiscards = 40;

    void PlaceInDiscard(Transform tile)
    {
        tile.SetParent(discardArea, false);
        tile.localScale    = Vector3.one;
        tile.localRotation = Quaternion.identity;

        // Remove LayoutElement so the GridLayoutGroup uses its own cell size
        LayoutElement le = tile.GetComponent<LayoutElement>();
        if (le != null) Destroy(le);

        // Hide the oldest tile once we exceed the cap
        if (discardArea.childCount > MaxVisibleDiscards)
            discardArea.GetChild(0).gameObject.SetActive(false);
    }

    // ── Deal ──────────────────────────────────────────────────────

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

            DealCPUTile(cpuLeftHand,  cpuLeftHandArea,  1);
            DealCPUTile(cpuTopHand,   cpuTopHandArea,   2);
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

    // ── Player actions ────────────────────────────────────────────

    public void ClaimOffDiscard()
    {
        if (playerHand.Count != 14)
        {
            statusText.text = "You cannot draw right now. You must have 14 tiles in your hand first.";
            return;
        }
    }

    public void DiscardSelectedTile()
    {

        if (playerHand.Count != 14)
        {
            statusText.text = "You cannot discard right now. You must have 14 tiles in your hand first.";
            return;
        }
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

        if (playerHand.Count != 13)
        {
            statusText.text = "You already drew.";
            return;
        }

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

        // Deselect any tile so the hand re-lays out cleanly with the new tile
        if (TileSelect.currentlySelected != null)
            TileSelect.currentlySelected.Deselect();

        playerHand.Add(drawnTile);
        GameObject tileGO = Instantiate(tilePrefab, playerHandArea, false);
        SetTileUI(tileGO, drawnTile);
        FormatPlayerTile(tileGO);

        statusText.text = "Tile drawn.";
        UIBuilder.instance.UpdateWallCount(Wall.instance.TilesRemaining());

        CheckWin();
    }

    public void CheckWin()
    {
        if (playerHand.Count == 14)
        {
            statusText.text = Win.IsWinningHand(playerHand)
                ? "You win!"
                : "Not a winning hand yet.";
        }
        else if (cpuLeftHand.Count == 14)
        {
            statusText.text = Win.IsWinningHand(cpuLeftHand)
                ? "CPU 1 wins!"
                : "Not a winning hand yet.";
        }
        else if (cpuTopHand.Count == 14)
        {
            statusText.text = Win.IsWinningHand(cpuTopHand)
                ? "CPU 2 wins!"
                : "Not a winning hand yet.";
        }
        else if (cpuRightHand.Count == 14)
        {
            statusText.text = Win.IsWinningHand(cpuRightHand)
                ? "CPU 3 wins!"
                : "Not a winning hand yet.";
        }
        else
        {
            statusText.text = "No wins exist.";
        }
    }

    // ── Turn management ───────────────────────────────────────────

    public void NextTurn()
    {
        currentPlayer = (currentPlayer + 1) % 4;
        if (Wall.instance.TilesRemaining() == 0)
        {
            statusText.text = "Draw! Wall is empty.";
            return;
        }
        UpdateTurnUI();

        if (currentPlayer != 0)
            Invoke(nameof(CPUTurn), 1.5f);
    }

    private void UpdateTurnUI()
    {
        turnText.text = currentPlayer switch
        {
            0 => "Player Turn",
            1 => "CPU Left Turn",
            2 => "CPU Top Turn",
            _ => "CPU Right Turn"
        };
    }

    private void CPUTurn()
    {
        Transform cpuArea;
        List<TileData> cpuHand;

        if (currentPlayer == 1)      { cpuArea = cpuLeftHandArea;  cpuHand = cpuLeftHand;  }
        else if (currentPlayer == 2) { cpuArea = cpuTopHandArea;   cpuHand = cpuTopHand;   }
        else                         { cpuArea = cpuRightHandArea; cpuHand = cpuRightHand; }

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

        UIBuilder.instance.UpdateWallCount(Wall.instance.TilesRemaining());

        CheckWin();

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
