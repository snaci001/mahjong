using System;
using UnityEngine;
using UnityEngine.UI;

public class TileSelect : MonoBehaviour
{
    public static TileSelect currentlySelected;

    /// <summary>
    /// Fires whenever selection state changes.
    /// True = a tile is now selected; False = nothing selected.
    /// UIBuilder and GameSceneManager both subscribe to this.
    /// </summary>
    public static event Action<bool> OnSelectionChanged;

    private bool selected = false;

    // Captured lazily on first interaction so the HorizontalLayoutGroup
    // has time to position the tile before we record its location.
    private bool positionCaptured = false;
    private Vector3 originalPosition;

    private Image tileImage;

    void Start()
    {
        tileImage = GetComponent<Image>();
    }

    public void ToggleSelect()
    {
        // Deselect whatever was previously chosen
        if (currentlySelected != null && currentlySelected != this)
            currentlySelected.Deselect();

        // Capture position the first time the player touches this tile
        // (layout group will have run by then)
        if (!positionCaptured)
        {
            originalPosition = transform.localPosition;
            positionCaptured = true;
        }

        if (!selected)
        {
            transform.localPosition = originalPosition + new Vector3(0, 20, 0);
            tileImage.color = Color.yellow;
            selected = true;
            currentlySelected = this;
            OnSelectionChanged?.Invoke(true);
        }
        else
        {
            Deselect();
        }
    }

    public void Deselect()
    {
        if (positionCaptured)
            transform.localPosition = originalPosition;

        tileImage.color = Color.white;
        selected = false;

        if (currentlySelected == this)
        {
            currentlySelected = null;
            OnSelectionChanged?.Invoke(false);
        }

        // Reset so the next selection captures the post-layout position again.
        // This matters if the hand re-layouts (e.g. a new tile is drawn).
        positionCaptured = false;
    }
}
