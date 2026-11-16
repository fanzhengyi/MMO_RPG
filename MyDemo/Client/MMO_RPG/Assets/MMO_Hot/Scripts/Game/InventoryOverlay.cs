using System;
using System.Collections.Generic;
using Fantasy;
using Fantasy.Async;
using GameConfig;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>背包视图只展示服务端快照；B 打开，拖动和整理都提交给 Game。</summary>
public sealed class InventoryOverlay : MonoBehaviour
{
    private const int Columns = 6;
    private const string PanelPath = "Assets/MMO_Hot/ArtRes/UISprites/Inventory/inventory_right.png";
    private static InventoryOverlay current;
    private readonly Dictionary<int, Entry> entries = new();
    private readonly Dictionary<string, Sprite> icons = new();
    private RectTransform panel;
    private RectTransform tooltip;
    private Text tooltipText;
    private Text status;
    private LoopListView2 list;
    private GameObject rowTemplate;
    private int capacity = 80;
    private ulong version;
    private bool requesting;
    private bool opened;
    private Font font;

    public struct Entry
    {
        public int Slot;
        public long InstanceId;
        public int ItemId;
        public int Count;
    }

    public static bool IsOpen => current != null && current.opened;

    public static void Toggle()
    {
        if (current != null) current.SetOpen(!current.opened);
    }

    public static void Show()
    {
        if (current != null) return;
        var root = new GameObject("Inventory", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        current = root.AddComponent<InventoryOverlay>();
    }

    public static void Hide()
    {
        if (current == null) return;
        Destroy(current.gameObject);
        current = null;
    }

    public static void RefreshVisible()
    {
        if (IsOpen) current.Request(0).Coroutine();
    }

    private void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "Arial" }, 18);
        panel = (RectTransform)ImageBox("Panel", transform, ResManager.Instance.Load<Sprite>(PanelPath),
            Color.white).transform;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1f, 0.5f);
        panel.sizeDelta = new Vector2(640, 840);
        panel.anchoredPosition = new Vector2(-12, 0);

        var title = Label("Title", panel, 30, new Color(1f, 0.81f, 0.48f));
        title.text = "背 包";
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        Place(title.rectTransform, new Vector2(195, -48), new Vector2(250, 44));

        var close = Button("Close", panel, "×", new Vector2(540, -53), new Vector2(45, 42));
        close.onClick.AddListener(() => SetOpen(false));
        var sort = Button("Sort", panel, "整 理", new Vector2(92, -126), new Vector2(120, 38));
        sort.onClick.AddListener(() => Request(2).Coroutine());
        status = Label("Status", panel, 15, new Color(0.68f, 0.79f, 0.82f));
        status.alignment = TextAnchor.MiddleRight;
        Place(status.rectTransform, new Vector2(388, -126), new Vector2(166, 38));

        var scrollObject = ImageBox("Grid", panel, null, new Color(0, 0, 0, 0));
        Place((RectTransform)scrollObject.transform, new Vector2(93, -185), new Vector2(465, 570));
        var scroll = scrollObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 36;
        var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        viewport.transform.SetParent(scrollObject.transform, false);
        Stretch((RectTransform)viewport.transform);
        var content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        scroll.viewport = (RectTransform)viewport.transform;
        scroll.content = (RectTransform)content.transform;

        rowTemplate = new GameObject("InventoryRow", typeof(RectTransform), typeof(LoopListViewItem2));
        rowTemplate.transform.SetParent(panel, false);
        ((RectTransform)rowTemplate.transform).sizeDelta = new Vector2(465, 76);
        for (var column = 0; column < Columns; column++)
        {
            var slotObject = ImageBox("Slot" + column, rowTemplate.transform, null,
                new Color(0.07f, 0.13f, 0.20f, 0.9f));
            Place((RectTransform)slotObject.transform, new Vector2(1 + column * 77, -1), new Vector2(72, 70));
            var icon = ImageBox("Icon", slotObject.transform, null, Color.white);
            Place((RectTransform)icon.transform, new Vector2(6, -5), new Vector2(60, 58));
            icon.AddComponent<InventoryIconDrag>();
            var count = Label("Count", slotObject.transform, 15, Color.white);
            count.alignment = TextAnchor.LowerRight;
            count.fontStyle = FontStyle.Bold;
            Place(count.rectTransform, new Vector2(4, -47), new Vector2(64, 20));
            slotObject.AddComponent<InventorySlotView>();
        }
        rowTemplate.SetActive(false);
        list = scrollObject.AddComponent<LoopListView2>();
        list.ItemPrefabDataList.Add(new ItemPrefabConfData { mItemPrefab = rowTemplate, mPadding = 4, mInitCreateCount = 7 });
        list.InitListView((capacity + Columns - 1) / Columns, GetRow);

        tooltip = (RectTransform)ImageBox("Tooltip", panel, null, new Color(0.025f, 0.055f, 0.09f, 0.98f)).transform;
        tooltip.GetComponent<Image>().raycastTarget = false;
        Place(tooltip, new Vector2(235, -230), new Vector2(320, 280));
        tooltipText = Label("Description", tooltip, 17, new Color(0.93f, 0.88f, 0.72f));
        tooltipText.supportRichText = false;
        tooltipText.verticalOverflow = VerticalWrapMode.Overflow;
        Place(tooltipText.rectTransform, new Vector2(15, -14), new Vector2(290, 250));
        tooltip.gameObject.SetActive(false);
        panel.gameObject.SetActive(false);
    }

    private LoopListViewItem2 GetRow(LoopListView2 view, int row)
    {
        if (row < 0 || row * Columns >= capacity) return null;
        var item = view.NewListViewItem("InventoryRow");
        for (var column = 0; column < Columns; column++)
        {
            var slot = item.transform.GetChild(column).GetComponent<InventorySlotView>();
            var index = row * Columns + column;
            slot.gameObject.SetActive(index < capacity);
            if (index >= capacity) continue;
            entries.TryGetValue(index, out var entry);
            slot.Bind(index, entry, entry.InstanceId == 0 ? null : ClientGameConfig.Tables.TbItem.Get(entry.ItemId),
                entry.InstanceId == 0 ? null : Icon(ClientGameConfig.Tables.TbItem.Get(entry.ItemId).Icon));
        }
        return item;
    }

    private Sprite Icon(string path)
    {
        if (!icons.TryGetValue(path, out var sprite))
            icons[path] = sprite = ResManager.Instance.Load<Sprite>(path);
        return sprite;
    }

    private void Update()
    {
        if (Keyboard.current == null || ChatOverlay.IsTyping) return;
        if (Keyboard.current.bKey.wasPressedThisFrame) Toggle();
        if (opened && Keyboard.current.escapeKey.wasPressedThisFrame) SetOpen(false);
    }

    private void SetOpen(bool value)
    {
        opened = value;
        panel.gameObject.SetActive(value);
        if (value) Request(0).Coroutine();
        else tooltip.gameObject.SetActive(false);
    }

    public void Move(int from, int to, long instanceId) => Request(1, from, to, instanceId).Coroutine();

    private async FTask Request(int operation, int from = 0, int to = 0, long instanceId = 0)
    {
        if (requesting) return;
        var session = NetworkManager.Instance.GateSession;
        if (session == null || !PlayerSelfModel.Instance.IsInWorld) return;
        var worldSession = PlayerSelfModel.Instance.WorldSessionId;
        requesting = true;
        try
        {
            using var response = await session.C2Inventory_Request(worldSession, operation, version, from, to, instanceId);
            if (!PlayerSelfModel.Instance.AcceptsWorld(worldSession)) return;
            if (response.ErrorCode != 0 || response.Result == ResultCode.InvalidWorldSession)
            {
                TipManager.Instance.ShowTip("背包操作失败，请重试");
                return;
            }
            capacity = response.Capacity;
            version = response.Version;
            entries.Clear();
            foreach (var item in response.Entries)
                entries[item.Slot] = new Entry { Slot = item.Slot, InstanceId = item.InstanceId,
                    ItemId = item.ItemId, Count = item.Count };
            list.SetListItemCount((capacity + Columns - 1) / Columns, false);
            list.RefreshAllShownItem();
            status.text = $"金币 {PlayerSelfModel.Instance.Gold}  ·  {entries.Count}/{capacity}";
            tooltip.gameObject.SetActive(false);
            if (response.Result != ResultCode.Success) TipManager.Instance.ShowTip("背包已更新，请重试操作");
        }
        catch (Exception exception) { Log.Error(exception); }
        finally { requesting = false; }
    }

    public void ShowDetails(Entry entry)
    {
        if (entry.InstanceId == 0) return;
        var item = ClientGameConfig.Tables.TbItem.Get(entry.ItemId);
        tooltipText.text = $"{item.Name}\n{item.Quality} · {item.Type}\n\n{item.Description}\n\n等级要求 {item.RequiredLevel}  ·  售价 {item.SellPrice}";
        tooltip.gameObject.SetActive(true);
        tooltip.SetAsLastSibling();
    }

    public void HideDetails() => tooltip.gameObject.SetActive(false);

    private void OnDestroy()
    {
        foreach (var path in icons.Keys) ResManager.Instance.Unload<Sprite>(path);
        if (font != null) Destroy(font);
    }

    private Button Button(string name, Transform parent, string caption, Vector2 position, Vector2 size)
    {
        var obj = ImageBox(name, parent, null, new Color(0.14f, 0.25f, 0.34f, 0.95f));
        Place((RectTransform)obj.transform, position, size);
        var button = obj.AddComponent<Button>();
        var label = Label("Caption", obj.transform, 19, new Color(1, 0.85f, 0.56f));
        label.text = caption;
        label.alignment = TextAnchor.MiddleCenter;
        Stretch(label.rectTransform);
        return button;
    }

    private Text Label(string name, Transform parent, int size, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        obj.transform.SetParent(parent, false);
        var label = obj.GetComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    private static GameObject ImageBox(string name, Transform parent, Sprite sprite, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        var image = obj.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        return obj;
    }

    private static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}

/// <summary>格子绑定索引和物品快照；复用时覆盖旧数据。</summary>
public sealed class InventorySlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private InventoryOverlay owner;
    private Image icon;
    private Text count;
    public InventoryOverlay.Entry Entry { get; private set; }
    public int Slot { get; private set; }

    private void Awake()
    {
        owner = GetComponentInParent<InventoryOverlay>();
        icon = transform.Find("Icon").GetComponent<Image>();
        count = transform.Find("Count").GetComponent<Text>();
    }

    public void Bind(int slot, InventoryOverlay.Entry entry, Item config, Sprite sprite)
    {
        Slot = slot;
        Entry = entry;
        icon.sprite = sprite;
        icon.enabled = sprite != null;
        count.text = entry.Count > 1 ? entry.Count.ToString() : "";
        GetComponent<Image>().color = config == null ? new Color(0.07f, 0.13f, 0.20f, 0.9f)
            : Color.Lerp(new Color(0.07f, 0.13f, 0.20f, 0.9f), new Color(0.55f, 0.35f, 0.12f, 0.9f),
                ((int)config.Quality - 1) / 5f);
    }

    public void OnPointerEnter(PointerEventData eventData) => owner.ShowDetails(Entry);
    public void OnPointerExit(PointerEventData eventData) => owner.HideDetails();
    public void DropOn(InventorySlotView target) => owner.Move(Slot, target.Slot, Entry.InstanceId);
}

/// <summary>拖拽只记录源物品实例；服务端决定合并、交换或拒绝。</summary>
public sealed class InventoryIconDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private int sourceSlot;
    private long sourceInstanceId;
    private InventoryOverlay owner;
    private GameObject ghost;

    public void OnBeginDrag(PointerEventData eventData)
    {
        var source = GetComponentInParent<InventorySlotView>();
        if (source.Entry.InstanceId == 0) return;
        sourceSlot = source.Slot;
        sourceInstanceId = source.Entry.InstanceId;
        owner = GetComponentInParent<InventoryOverlay>();
        ghost = new GameObject("DraggedIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ghost.transform.SetParent(GetComponentInParent<Canvas>().transform, false);
        var image = ghost.GetComponent<Image>();
        image.sprite = GetComponent<Image>().sprite;
        image.raycastTarget = false;
        ((RectTransform)ghost.transform).sizeDelta = new Vector2(68, 68);
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghost != null) ghost.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ghost == null) return;
        var target = eventData.pointerCurrentRaycast.gameObject?.GetComponentInParent<InventorySlotView>();
        if (target != null) owner.Move(sourceSlot, target.Slot, sourceInstanceId);
        Destroy(ghost);
        ghost = null;
    }
}
