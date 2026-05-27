using UnityEngine;
using TMPro;

public class GameSceneManager : MonoBehaviour
{
    public Transform discardArea;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI turnText;

    public Transform playerHandArea;
    public GameObject tilePrefab;

    public Hand playerHand;

    private bool hasDrawnTile = false;
    private int currentPlayer = 0;
    // 0 = Player, 1 = CPU Left, 2 = CPU Top, 3 = CPU Right

    void Start()
    {
        UpdateTurnUI();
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
            statusText.text = "No tiles left in wall.";
            return;
        }

        playerHand.AddTile(drawnTile);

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
            bool didWin = Win.IsWinningHand(playerHand.playerHand);

            if (didWin)
            {
                statusText.text = "Winning hand!";
            }
            else
            {
                statusText.text = "Not a winning hand.";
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
        statusText.text = "CPU discarded a tile.";
        NextTurn();
    }
}