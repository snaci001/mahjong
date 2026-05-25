using UnityEngine;
using UnityEngine.UI;

public class TileSelect : MonoBehaviour
{
    public static TileSelect currentlySelected;

    private bool selected = false;
    private Vector3 originalPosition;
    private Image tileImage;

    void Start()
    {
        originalPosition = transform.localPosition;
        tileImage = GetComponent<Image>();
    }

    public void ToggleSelect()
    {
        if (currentlySelected != null && currentlySelected != this)
        {
            currentlySelected.Deselect();
        }

        if (!selected)
        {
            transform.localPosition = originalPosition + new Vector3(0, 20, 0);
            tileImage.color = Color.yellow;
            selected = true;
            currentlySelected = this;
        }
        else
        {
            Deselect();
        }
    }

    public void Deselect()
    {
        transform.localPosition = originalPosition;
        tileImage.color = Color.white;
        selected = false;

        if (currentlySelected == this)
        {
            currentlySelected = null;
        }
    }
}