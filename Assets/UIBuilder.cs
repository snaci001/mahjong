using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Self-installs into GameScene automatically — no manual scene setup required.
/// Runs before GameSceneManager (DefaultExecutionOrder -100).
/// </summary>
[DefaultExecutionOrder(-100)]
public class UIBuilder : MonoBehaviour
{
    public static UIBuilder instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoInstall()
    {
        if (SceneManager.GetActiveScene().name != "GameScene") return;
        if (instance != null) return;
        new GameObject("UIBuilder").AddComponent<UIBuilder>();
    }

    // References consumed by GameSceneManager
    [HideInInspector] public Transform playerHandArea;
    [HideInInspector] public Transform cpuLeftHandArea;
    [HideInInspector] public Transform cpuTopHandArea;
    [HideInInspector] public Transform cpuRightHandArea;
    [HideInInspector] public Transform discardArea;
    [HideInInspector] public TextMeshProUGUI statusText;
    [HideInInspector] public TextMeshProUGUI turnText;
    [HideInInspector] public Button drawButton;
    [HideInInspector] public Button discardButton;
    [HideInInspector] public Button checkWinButton;

    TextMeshProUGUI wallInfoText;

    // ── Palette ──────────────────────────────────────────────────
    static readonly Color FeltGreen = Hex("0B5D3B");
    static readonly Color DarkFelt  = Hex("08472D");
    static readonly Color DarkWood  = new Color(0.239f, 0.157f, 0.090f, 0.80f);
    static readonly Color DeepRed   = Hex("8B1A1A");
    static readonly Color DeepRedHL = Hex("A52828");
    static readonly Color Gold      = Hex("D4AF37");

    Canvas uiCanvas;

    // ── Lifecycle ────────────────────────────────────────────────

    void Awake()
    {
        instance = this;
        SetCameraBackground();
        BuildCanvas();
        DisableOldCanvases();
        TileSelect.OnSelectionChanged += OnTileSelectionChanged;
    }

    void OnDestroy()
    {
        TileSelect.OnSelectionChanged -= OnTileSelectionChanged;
    }

    void OnTileSelectionChanged(bool hasSelection)
    {
        if (discardButton != null)
            discardButton.interactable = hasSelection;
    }

    // ── Camera ────────────────────────────────────────────────────

    void SetCameraBackground()
    {
        if (Camera.main == null) return;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = FeltGreen;
    }

    // ── Canvas ───────────────────────────────────────────────────

    void DisableOldCanvases()
    {
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            if (c != uiCanvas) c.enabled = false;
    }

    void BuildCanvas()
    {
        GameObject cgo = new GameObject("UICanvas");
        uiCanvas = cgo.AddComponent<Canvas>();
        uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        uiCanvas.sortingOrder = 10;
        cgo.AddComponent<GraphicRaycaster>();

        CanvasScaler cs = cgo.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;

        if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));

        Transform root = cgo.transform;
        CreateBackground(root);
        CreateCenterPlayfield(root);
        CreatePlayerHand(root);
        CreateCPUTopHand(root);
        CreateCPULeftHand(root);
        CreateCPURightHand(root);
        CreateActionButtons(root);
        CreateWindLabels(root);   // outside all panels, no overlap
    }

    // ── 1. Full-screen background ─────────────────────────────────

    void CreateBackground(Transform root)
    {
        GameObject go = new GameObject("Background");
        go.transform.SetParent(root, false);
        Image img = go.AddComponent<Image>();
        img.color = FeltGreen;
        img.raycastTarget = false;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    // ── 2. Center playfield ───────────────────────────────────────
    // Dimensions chosen so the discard grid fills horizontally without
    // growing downward past the panel boundary.
    //
    // Layout math (10 columns, 38x52 tiles, 2px spacing):
    //   Grid width  = 10×38 + 9×2 + 8 padding = 406px  → panel width 640 has room
    //   Grid height = 3 rows × (52+2) = 162px + 8 pad   → fits in 280px panel height
    //
    // Vertical stack (canvas bottom → top):
    //   Player hand   y=6..134   (128px)
    //   Gap                       30px
    //   Button row    y=170..222  (52px)
    //   Gap                       ~78px
    //   Center panel  y=300..580  (280px, centered at ~440 which is slightly below canvas mid)
    //
    // Center panel anchoredPosition=(0,20) keeps it roughly centered while
    // clearing the button row by a comfortable margin.

    void CreateCenterPlayfield(Transform root)
    {
        // 640×280 panel, nudged slightly above canvas center
        GameObject panel = MakePanel(root, "CenterPlayfield", DarkFelt,
            new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(640, 280));

        // ── Info bar (top strip: turn label + wall counter) ──
        GameObject infoBar = new GameObject("InfoBar");
        infoBar.transform.SetParent(panel.transform, false);
        RectTransform ibRT = infoBar.AddComponent<RectTransform>();
        ibRT.anchorMin = new Vector2(0, 1); ibRT.anchorMax = new Vector2(1, 1);
        ibRT.pivot = new Vector2(0.5f, 1);
        ibRT.anchoredPosition = new Vector2(0, 0);
        ibRT.sizeDelta = new Vector2(0, 30);
        HorizontalLayoutGroup ibHLG = infoBar.AddComponent<HorizontalLayoutGroup>();
        ibHLG.childAlignment = TextAnchor.MiddleLeft;
        ibHLG.childForceExpandWidth = true;
        ibHLG.childForceExpandHeight = false;
        ibHLG.padding = new RectOffset(6, 6, 0, 0);

        turnText     = MakeTMP(infoBar.transform, "TurnText", "Player Turn", 14, Gold, TextAlignmentOptions.Left);
        wallInfoText = MakeTMP(infoBar.transform, "WallInfo",
            "Wall: 136  |  East Round 1", 13, Color.white, TextAlignmentOptions.Right);

        // ── Status text (bottom strip) ──
        statusText = MakeTMP(panel.transform, "StatusText",
            "Draw a tile to begin.", 13, Color.white, TextAlignmentOptions.Center);
        RectTransform stRT = statusText.GetComponent<RectTransform>();
        stRT.anchorMin = new Vector2(0, 0); stRT.anchorMax = new Vector2(1, 0);
        stRT.pivot = new Vector2(0.5f, 0);
        stRT.anchoredPosition = new Vector2(0, 4);
        stRT.sizeDelta = new Vector2(-16, 24);

        // ── Discard grid (fills between info bar and status strip) ──
        // 10 columns × 38px cells + 9×2px spacing + 8px left+right padding = 406px
        // 3 rows     × 52px cells + 2×2px spacing + 8px top+bottom padding = 168px
        // Panel interior (280-30-24=226px) comfortably fits 3 rows.
        GameObject discardGO = new GameObject("DiscardArea");
        discardGO.transform.SetParent(panel.transform, false);
        RectTransform dRT = discardGO.AddComponent<RectTransform>();
        dRT.anchorMin = Vector2.zero; dRT.anchorMax = Vector2.one;
        dRT.offsetMin = new Vector2(6, 28);  // above status text
        dRT.offsetMax = new Vector2(-6, -32); // below info bar

        GridLayoutGroup grid = discardGO.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(38, 52);
        grid.spacing = new Vector2(2, 2);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 10;
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.padding = new RectOffset(4, 4, 4, 4);
        discardArea = discardGO.transform;
    }

    // ── 3. Player hand — bottom center ───────────────────────────
    // Anchor: (0.5, 0) = bottom-center. Panel extends upward from the bottom edge.

    void CreatePlayerHand(Transform root)
    {
        // pos=(0,6): 6px gap from the very bottom of the screen
        GameObject panel = MakePanel(root, "PlayerHand", DarkWood,
            new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(1340, 128));

        playerHandArea = MakeTileArea(panel.transform).transform;
        HorizontalLayoutGroup hlg = playerHandArea.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 3;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
    }

    // ── 4. CPU top — top center ───────────────────────────────────
    // Width sized to fit 14 tiles (40px + 2px spacing) + padding = ~640px.
    // No rotation — avoids the pivot-flip that sent the panel off-screen.

    void CreateCPUTopHand(Transform root)
    {
        // 14 tiles × 40px + 13 gaps × 2px + 16px padding = 618 → use 640
        GameObject panel = MakePanel(root, "CPUTopHand", DarkWood,
            new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(640, 68));

        cpuTopHandArea = MakeTileArea(panel.transform).transform;
        HorizontalLayoutGroup hlg = cpuTopHandArea.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 2;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
    }

    // ── 5. CPU left — left center, rotated 90° ───────────────────
    // Panel sizeDelta=(620,68): after 90° CCW rotation appears 68px wide × 620px tall.
    // pivot=(0.5,0.5) so rotation is around panel center, keeping it screen-centered.

    void CreateCPULeftHand(Transform root)
    {
        // anchor=(0,0.5) left-center, pivot=(0.5,0.5) panel-center
        // pos=(34,0): pivot sits 34px from left edge so panel edge is flush (68/2=34)
        GameObject panel = MakePanel(root, "CPULeftHand", DarkWood,
            new Vector2(0, 0.5f), new Vector2(34, 0), new Vector2(620, 68));
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.pivot = new Vector2(0.5f, 0.5f); // override — MakePanel set pivot=anchor
        prt.localRotation = Quaternion.Euler(0, 0, 90);

        cpuLeftHandArea = MakeTileArea(panel.transform).transform;
        HorizontalLayoutGroup hlg = cpuLeftHandArea.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 2;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
    }

    // ── 6. CPU right — right center, rotated -90° ────────────────
    // Mirror of left: anchor=(1,0.5), pos=(-34,0), pivot=(0.5,0.5)

    void CreateCPURightHand(Transform root)
    {
        GameObject panel = MakePanel(root, "CPURightHand", DarkWood,
            new Vector2(1, 0.5f), new Vector2(-34, 0), new Vector2(620, 68));
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.pivot = new Vector2(0.5f, 0.5f);
        prt.localRotation = Quaternion.Euler(0, 0, -90);

        cpuRightHandArea = MakeTileArea(panel.transform).transform;
        HorizontalLayoutGroup hlg = cpuRightHandArea.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 2;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
    }

    // ── 7. Action buttons ─────────────────────────────────────────
    // Player panel: anchor bottom, pos=(0,6), height=128 → top edge at y=134.
    // Button row bottom at y=170 → 36px gap above player panel. Clean separation.

    void CreateActionButtons(Transform root)
    {
        GameObject row = new GameObject("ActionButtons");
        row.transform.SetParent(root, false);
        RectTransform rt = row.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0);
        rt.pivot = new Vector2(0.5f, 0);
        rt.anchoredPosition = new Vector2(0, 170);  // was 140 — 36px gap above player hand
        rt.sizeDelta = new Vector2(580, 52);

        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 16;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        drawButton     = MakeButton(row.transform, "DrawBtn",     "DRAW",      160, 52);
        discardButton  = MakeButton(row.transform, "DiscardBtn",  "DISCARD",   160, 52);
        checkWinButton = MakeButton(row.transform, "CheckWinBtn", "CHECK WIN", 210, 52);
        discardButton.interactable = false;
    }

    // ── 8. Wind seat labels — outside hand panels, no overlap ─────
    // Each label is a canvas-level element placed beside its hand panel,
    // facing the center of the table.

    void CreateWindLabels(Transform root)
    {
        // East  — right of player hand, clear of button row
        WindLabel(root, "East",  new Vector2(0.5f, 0), new Vector2(720, 70));
        // West  — just below top CPU panel (panel height=68, so -80 clears it)
        WindLabel(root, "West",  new Vector2(0.5f, 1), new Vector2(0, -80));
        // North — right of left CPU panel edge (panel on-screen width=68, so 80px from left)
        WindLabel(root, "North", new Vector2(0, 0.5f), new Vector2(82, 0));
        // South — left of right CPU panel edge
        WindLabel(root, "South", new Vector2(1, 0.5f), new Vector2(-82, 0));
    }

    void WindLabel(Transform root, string text, Vector2 anchor, Vector2 pos)
    {
        TextMeshProUGUI tmp = MakeTMP(root, "Wind_" + text, text, 15, Gold, TextAlignmentOptions.Center);
        tmp.fontStyle = FontStyles.Bold;
        tmp.enableWordWrapping = false;
        RectTransform rt = tmp.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(80, 22);
    }

    // ── Public API ────────────────────────────────────────────────

    public void UpdateWallCount(int remaining)
    {
        if (wallInfoText != null)
            wallInfoText.text = $"Wall: {remaining}  |  East Round 1";
    }

    public void PopulateGameSceneManager(GameSceneManager gsm)
    {
        gsm.playerHandArea   = playerHandArea;
        gsm.cpuLeftHandArea  = cpuLeftHandArea;
        gsm.cpuTopHandArea   = cpuTopHandArea;
        gsm.cpuRightHandArea = cpuRightHandArea;
        gsm.discardArea      = discardArea;
        gsm.statusText       = statusText;
        gsm.turnText         = turnText;
    }

    // ── Helpers ───────────────────────────────────────────────────

    // Single-point-anchored panel (anchor == pivot for intuitive anchoredPosition)
    GameObject MakePanel(Transform parent, string name, Color color,
        Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = color;   // Image creates RectTransform implicitly
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go;
    }

    // Full-panel tile container with uniform padding (no wind label cutout needed)
    GameObject MakeTileArea(Transform panel)
    {
        GameObject go = new GameObject("TileArea");
        go.transform.SetParent(panel, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(8, 6);
        rt.offsetMax = new Vector2(-8, -6);
        return go;
    }

    TextMeshProUGUI MakeTMP(Transform parent, string name, string text,
        float fontSize, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }

    // FIX: Image added first (creates RectTransform), then LayoutElement added
    // so HorizontalLayoutGroup knows the button's explicit width and height.
    // Without LayoutElement, HLG collapses buttons to ~0 width and TMP wraps
    // each character onto its own line.
    Button MakeButton(Transform parent, string name, string label, float w, float h)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        // Image must come before GetComponent<RectTransform>() — it creates the RT
        Image img = go.AddComponent<Image>();
        img.color = DeepRed;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(w, h);

        // Explicit layout size — prevents HLG from collapsing the button
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minWidth      = w;
        le.minHeight     = h;
        le.preferredWidth  = w;
        le.preferredHeight = h;

        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor      = DeepRed;
        cb.highlightedColor = DeepRedHL;
        cb.pressedColor     = new Color(0.40f, 0.06f, 0.06f, 1f);
        cb.disabledColor    = new Color(0.35f, 0.35f, 0.35f, 0.50f);
        btn.colors = cb;
        btn.targetGraphic = img;

        // Label — word wrap off so "CHECK WIN" stays on one line
        TextMeshProUGUI tmp = MakeTMP(go.transform, "Label", label, 20, Color.white, TextAlignmentOptions.Center);
        tmp.fontStyle = FontStyles.Bold;
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
        RectTransform trt = tmp.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        return btn;
    }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out Color c);
        return c;
    }
}
