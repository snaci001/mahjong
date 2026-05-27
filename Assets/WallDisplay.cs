using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class WallDisplay : MonoBehaviour
{
    public GameObject wallTilePrefab;
    public Transform pileAnchor;
    public TextMeshProUGUI tileCountText;

    public float stackOffsetX = 1.5f;
    public float stackOffsetY = 1.5f;
    public int maxVisibleTiles = 20;

    private List<GameObject> pileObjects = new List<GameObject>();

    void Start()
    {
        if (Wall.instance == null)
        {
            Debug.LogError("Wall instance not found!");
            return;
        }
        BuildPile();
    }

    void BuildPile()
    {
        int toSpawn = Mathf.Min(Wall.instance.TilesRemaining(), maxVisibleTiles);

        for (int i = 0; i < toSpawn; i++)
        {
            GameObject tile = Instantiate(wallTilePrefab, pileAnchor);
            tile.transform.localPosition = new Vector3(
                i * stackOffsetX,
                i * stackOffsetY,
                0
            );
            pileObjects.Add(tile);
        }

        UpdateCountText();
    }

    public void RemoveTopTile()
    {
        if (pileObjects.Count == 0) return;

        int last = pileObjects.Count - 1;
        Destroy(pileObjects[last]);
        pileObjects.RemoveAt(last);

        UpdateCountText();
    }

    void UpdateCountText()
    {
        if (tileCountText != null)
            tileCountText.text = $"Wall: {Wall.instance.TilesRemaining()}";
    }
}