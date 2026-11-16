using System;
using System.Collections.Generic;
using Fantasy;
using Fantasy.Async;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>个人邮件窗口。M 键开关；只复制网络响应中的值，不持有池化消息。</summary>
public sealed class MailOverlay : MonoBehaviour
{
    private sealed class MailView
    {
        public long Id;
        public string Sender;
        public string Title;
        public string Content;
        public long SentAtUnixMs;
        public long ExpiresAtUnixMs;
        public long Gold;
        public bool Read;
        public bool Claimed;
        public readonly List<(int ItemId, int Count)> Items = new();
    }

    private static MailOverlay current;
    private readonly List<MailView> mails = new();
    private readonly Button[] rows = new Button[8];
    private readonly Text[] rowLabels = new Text[8];
    private RectTransform panel;
    private Text pageLabel;
    private Text detail;
    private Button claim;
    private Button delete;
    private Font font;
    private int page;
    private long selectedId;
    private bool opened;
    private bool requesting;

    public static bool IsOpen => current != null && current.opened;

    public static void Toggle()
    {
        if (current != null) current.SetOpen(!current.opened);
    }

    public static void Show()
    {
        if (current != null) return;
        var root = new GameObject("Mail", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        root.GetComponent<Canvas>().sortingOrder = 111;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        current = root.AddComponent<MailOverlay>();
    }

    public static void Hide()
    {
        if (current == null) return;
        Destroy(current.gameObject);
        current = null;
    }

    private void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "Arial" }, 18);
        var sprite = ResManager.Instance.Load<Sprite>("Assets/MMO_Hot/ArtRes/UISprites/Inventory/inventory_right.png");
        panel = Rect("Panel", transform, sprite, Color.white);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0f, 0.5f);
        panel.sizeDelta = new Vector2(670, 840);
        panel.anchoredPosition = new Vector2(15, 0);
        var title = Label("Title", panel, "信 件", 26, new Color(1f, .82f, .48f));
        Place(title.rectTransform, 215, -47, 230, 38);
        Button("Close", panel, "×", 588, -48, 42, 40, () => SetOpen(false));
        for (var i = 0; i < rows.Length; i++)
        {
            var index = i;
            rows[i] = Button("Row" + i, panel, "", 88, -125 - i * 68, 213, 58,
                () => Select(index + page * rows.Length));
            rowLabels[i] = rows[i].GetComponentInChildren<Text>();
        }
        Button("Prev", panel, "‹", 97, -697, 48, 36, () => { page = Math.Max(0, page - 1); Refresh(); });
        pageLabel = Label("Page", panel, "", 16, new Color(.8f, .84f, .9f));
        pageLabel.alignment = TextAnchor.MiddleCenter;
        Place(pageLabel.rectTransform, 153, -697, 93, 36);
        Button("Next", panel, "›", 252, -697, 48, 36, () =>
        {
            page = Math.Min(Math.Max(0, (mails.Count - 1) / rows.Length), page + 1);
            Refresh();
        });
        var detailArea = Rect("DetailArea", panel, null, new Color(0, 0, 0, .01f));
        Place(detailArea, 333, -128, 285, 520);
        var detailScroll = detailArea.gameObject.AddComponent<ScrollRect>();
        detailScroll.horizontal = false;
        detailScroll.movementType = ScrollRect.MovementType.Clamped;
        var detailViewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        detailViewport.transform.SetParent(detailArea, false);
        var viewportRect = (RectTransform)detailViewport.transform;
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = viewportRect.offsetMax = Vector2.zero;
        detail = Label("Detail", detailViewport.transform, "", 16, new Color(.94f, .9f, .78f));
        detail.supportRichText = false;
        detail.horizontalOverflow = HorizontalWrapMode.Wrap;
        detail.verticalOverflow = VerticalWrapMode.Overflow;
        detail.rectTransform.anchorMin = new Vector2(0, 1);
        detail.rectTransform.anchorMax = new Vector2(1, 1);
        detail.rectTransform.pivot = new Vector2(0, 1);
        detail.rectTransform.anchoredPosition = Vector2.zero;
        detail.rectTransform.sizeDelta = Vector2.zero;
        detail.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        detailScroll.viewport = viewportRect;
        detailScroll.content = detail.rectTransform;
        claim = Button("Claim", panel, "领取附件", 328, -697, 138, 43, () => Request(2, selectedId).Coroutine());
        delete = Button("Delete", panel, "删除", 488, -697, 108, 43, () => Request(3, selectedId).Coroutine());
        panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || ChatOverlay.IsTyping) return;
        if (Keyboard.current.mKey.wasPressedThisFrame) Toggle();
        if (opened && Keyboard.current.escapeKey.wasPressedThisFrame) SetOpen(false);
    }

    private void SetOpen(bool value)
    {
        opened = value;
        panel.gameObject.SetActive(value);
        if (value) Request(0, 0).Coroutine();
    }

    private async FTask Request(int operation, long mailId)
    {
        if (requesting) return;
        var session = NetworkManager.Instance.GateSession;
        if (session == null || !PlayerSelfModel.Instance.IsInWorld) return;
        var worldSession = PlayerSelfModel.Instance.WorldSessionId;
        requesting = true;
        try
        {
            using var response = await session.C2Mail_Request(worldSession, operation, mailId);
            if (this == null || !PlayerSelfModel.Instance.AcceptsWorld(worldSession)) return;
            if (response.ErrorCode != 0 || response.Result != ResultCode.Success)
            {
                TipManager.Instance.ShowTip(response.Result == ResultCode.MailboxFull
                    ? "背包空间不足，无法领取附件" : "邮件操作失败");
                return;
            }
            mails.Clear();
            PlayerSelfModel.Instance.Gold = response.Gold;
            foreach (var item in response.Mails)
            {
                var copy = new MailView
                {
                    Id = item.MailId, Sender = item.Sender, Title = item.Title,
                    Content = item.Content, Gold = item.Gold, Read = item.IsRead, Claimed = item.Claimed,
                    SentAtUnixMs = item.SentAtUnixMs, ExpiresAtUnixMs = item.ExpiresAtUnixMs
                };
                foreach (var attachment in item.Items)
                    copy.Items.Add((attachment.ItemId, attachment.Count));
                mails.Add(copy);
            }
            if (operation == 3) selectedId = 0;
            page = Math.Min(page, Math.Max(0, (mails.Count - 1) / rows.Length));
            Refresh();
            if (operation == 2) InventoryOverlay.RefreshVisible();
        }
        catch (Exception exception) { Log.Error(exception); }
        finally { requesting = false; }
    }

    private void Select(int index)
    {
        if (index >= mails.Count) return;
        selectedId = mails[index].Id;
        if (!mails[index].Read) Request(1, selectedId).Coroutine();
        Refresh();
    }

    private void Refresh()
    {
        for (var i = 0; i < rows.Length; i++)
        {
            var index = page * rows.Length + i;
            rows[i].gameObject.SetActive(index < mails.Count);
            if (index < mails.Count)
                rowLabels[i].text = (mails[index].Read ? "  " : "● ") + mails[index].Title;
        }
        pageLabel.text = $"{page + 1}/{Math.Max(1, (mails.Count + rows.Length - 1) / rows.Length)}";
        var selected = mails.Find(item => item.Id == selectedId);
        if (selected == null)
        {
            detail.text = mails.Count == 0 ? "暂无邮件" : "请选择一封邮件";
            claim.gameObject.SetActive(false);
            delete.gameObject.SetActive(false);
            return;
        }
        var attachments = "";
        foreach (var item in selected.Items)
        {
            var config = ClientGameConfig.Tables.TbItem.GetOrDefault(item.ItemId);
            attachments += "\n" + (config?.Name ?? item.ItemId.ToString()) + " × " + item.Count;
        }
        var sent = DateTimeOffset.FromUnixTimeMilliseconds(selected.SentAtUnixMs).ToLocalTime();
        var expires = DateTimeOffset.FromUnixTimeMilliseconds(selected.ExpiresAtUnixMs).ToLocalTime();
        detail.text = $"{selected.Title}\n发件人：{selected.Sender}\n发送：{sent:yyyy-MM-dd HH:mm}\n有效期至：{expires:yyyy-MM-dd}\n\n{selected.Content}\n\n附件：金币 {selected.Gold}{attachments}";
        claim.gameObject.SetActive(!selected.Claimed && (selected.Gold != 0 || selected.Items.Count != 0));
        delete.gameObject.SetActive(selected.Claimed || (selected.Gold == 0 && selected.Items.Count == 0));
    }

    private void OnDestroy()
    {
        if (font != null) Destroy(font);
    }

    private Button Button(string name, Transform parent, string caption, float x, float y, float w, float h, Action click)
    {
        var rect = Rect(name, parent, null, new Color(.06f, .15f, .22f, .95f));
        Place(rect, x, y, w, h);
        var button = rect.gameObject.AddComponent<Button>();
        button.onClick.AddListener(() => click());
        var label = Label("Caption", rect, caption, 17, new Color(.95f, .82f, .57f));
        label.alignment = TextAnchor.MiddleCenter;
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        return button;
    }

    private Text Label(string name, Transform parent, string value, int size, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        obj.transform.SetParent(parent, false);
        var text = obj.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.text = value;
        text.raycastTarget = false;
        return text;
    }

    private static RectTransform Rect(string name, Transform parent, Sprite sprite, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        var image = obj.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        return (RectTransform)obj.transform;
    }

    private static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }
}
