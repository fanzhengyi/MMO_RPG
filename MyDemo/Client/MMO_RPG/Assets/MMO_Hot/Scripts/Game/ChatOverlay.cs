using System.Collections.Generic;
using Fantasy;
using Fantasy.Async;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>游戏内世界聊天；消息数据与可视条目分离，条目由 SuperScrollView 复用。</summary>
public sealed class ChatOverlay : MonoBehaviour
{
    private const int MaxMessages = 200;
    private const string PanelSpritePath = "Assets/MMO_Hot/ArtRes/UISprites/Chat/chat_panel.png";
    private const string SendSpritePath = "Assets/MMO_Hot/ArtRes/UISprites/Chat/chat_send.png";
    private const string ItemPrefabName = "ChatMessageItem";

    private struct ChatMessage
    {
        public string NickName;
        public string Content;
        public bool IsSelf;
    }

    private static ChatOverlay current;
    private readonly List<ChatMessage> messages = new(MaxMessages);
    private LoopListView2 listView;
    private ScrollRect scrollRect;
    private RectTransform viewport;
    private InputField input;
    private Font font;
    private bool sending;

    public static bool IsTyping => current != null && current.input != null
        && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == current.input.gameObject;

    public static void Show()
    {
        if (current != null) return;
        var go = new GameObject("WorldChat", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        go.GetComponent<Canvas>().sortingOrder = 100;
        current = go.AddComponent<ChatOverlay>();
    }

    public static void Hide()
    {
        if (current == null) return;
        PlayerInputSource.SuppressGameplayInput = false;
        Destroy(current.gameObject);
        current = null;
    }

    public static void Receive(string nickName, string content, bool isSelf = false)
    {
        if (current == null) return;
        current.AddMessage(nickName, content, isSelf);
    }

    private void AddMessage(string nickName, string content, bool isSelf)
    {
        // 玩家翻看历史消息时保留位置；停在底部时自动跟随新消息。
        var followLatest = messages.Count == 0 || scrollRect.verticalNormalizedPosition < 0.05f;
        var droppedOldest = messages.Count == MaxMessages;
        if (droppedOldest) messages.RemoveAt(0);
        messages.Add(new ChatMessage { NickName = nickName, Content = content, IsSelf = isSelf });
        if (droppedOldest) listView.RefreshAllShownItem();
        else listView.SetListItemCount(messages.Count, false);
        if (followLatest)
            listView.MovePanelToItemIndex(messages.Count - 1, viewport.rect.height - 48f);
    }

    private LoopListViewItem2 GetItem(LoopListView2 view, int index)
    {
        if (index < 0 || index >= messages.Count) return null;
        var item = view.NewListViewItem(ItemPrefabName);
        var message = messages[index];
        item.GetComponent<ChatMessageItem>().Bind(message.NickName, message.Content, message.IsSelf);
        return item;
    }

    private void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "Arial" }, 16);
        var panel = ImageBox("ChatPanel", transform, ResManager.Instance.Load<Sprite>(PanelSpritePath), Color.white);
        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = panelRect.anchorMax = Vector2.zero;
        panelRect.pivot = Vector2.zero;
        panelRect.anchoredPosition = new Vector2(20, 20);
        panelRect.sizeDelta = new Vector2(520, 320);
        panel.GetComponent<Image>().raycastTarget = false;

        var title = Label("Title", panel.transform, 19, new Color(1f, 0.83f, 0.53f));
        title.text = "世界频道";
        title.fontStyle = FontStyle.Bold;
        Place(title.rectTransform, new Vector2(30, -25), new Vector2(128, 29));
        var status = Label("Status", panel.transform, 11, new Color(0.53f, 0.73f, 0.8f));
        status.text = "WORLD CHAT";
        Place(status.rectTransform, new Vector2(152, -33), new Vector2(90, 20));

        var list = ImageBox("MessageList", panel.transform, null, new Color(0, 0, 0, 0));
        Place((RectTransform)list.transform, new Vector2(29, -68), new Vector2(460, 183));
        scrollRect = list.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 20;

        var viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        viewportObject.transform.SetParent(list.transform, false);
        viewport = (RectTransform)viewportObject.transform;
        Stretch(viewport);
        var content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport, false);
        scrollRect.viewport = viewport;
        scrollRect.content = (RectTransform)content.transform;

        // 模板仅供对象池复制，滚动时创建和回收可见的消息项。
        var template = new GameObject(ItemPrefabName, typeof(RectTransform), typeof(LoopListViewItem2));
        template.transform.SetParent(panel.transform, false);
        ((RectTransform)template.transform).sizeDelta = new Vector2(460, 48);
        var sender = Label("Sender", template.transform, 15, new Color(0.96f, 0.78f, 0.48f));
        sender.fontStyle = FontStyle.Bold;
        Place(sender.rectTransform, new Vector2(8, -4), new Vector2(438, 23));
        var body = Label("Body", template.transform, 14, new Color(0.9f, 0.94f, 0.98f));
        body.supportRichText = false;
        body.horizontalOverflow = HorizontalWrapMode.Wrap;
        body.verticalOverflow = VerticalWrapMode.Overflow;
        Place(body.rectTransform, new Vector2(8, -25), new Vector2(438, 20));
        var separator = ImageBox("Separator", template.transform, null, new Color(0.68f, 0.58f, 0.37f, 0.22f));
        var separatorRect = (RectTransform)separator.transform;
        separatorRect.anchorMin = new Vector2(0, 0);
        separatorRect.anchorMax = new Vector2(1, 0);
        separatorRect.pivot = new Vector2(0.5f, 0);
        separatorRect.sizeDelta = new Vector2(-16, 1);
        separatorRect.anchoredPosition = Vector2.zero;
        template.AddComponent<ChatMessageItem>();
        template.SetActive(false);

        listView = list.AddComponent<LoopListView2>();
        listView.ItemPrefabDataList.Add(new ItemPrefabConfData { mItemPrefab = template, mPadding = 3, mInitCreateCount = 5 });
        listView.InitListView(0, GetItem);

        var field = ImageBox("Input", panel.transform, null, new Color(0.045f, 0.095f, 0.14f, 0.95f));
        Place((RectTransform)field.transform, new Vector2(29, -266), new Vector2(378, 32));
        input = field.AddComponent<InputField>();
        input.textComponent = Label("Text", field.transform, 16, Color.white);
        input.textComponent.supportRichText = false;
        Place(input.textComponent.rectTransform, new Vector2(9, -3), new Vector2(360, 26));
        input.placeholder = Label("Placeholder", field.transform, 14, new Color(0.52f, 0.66f, 0.72f));
        ((Text)input.placeholder).text = "输入消息，按 Enter 发送";
        Place(((Text)input.placeholder).rectTransform, new Vector2(9, -3), new Vector2(360, 26));
        input.characterLimit = 120;
        input.onEndEdit.AddListener(_ =>
        {
            if (Keyboard.current != null && (Keyboard.current.enterKey.wasPressedThisFrame
                || Keyboard.current.numpadEnterKey.wasPressedThisFrame)) Send().Coroutine();
        });

        var send = ImageBox("Send", panel.transform, ResManager.Instance.Load<Sprite>(SendSpritePath), Color.white);
        Place((RectTransform)send.transform, new Vector2(415, -264), new Vector2(76, 36));
        send.AddComponent<Button>().onClick.AddListener(() => Send().Coroutine());
        var caption = Label("Caption", send.transform, 15, Color.white);
        caption.text = "发送";
        caption.fontStyle = FontStyle.Bold;
        caption.alignment = TextAnchor.MiddleCenter;
        Stretch(caption.rectTransform);
    }

    private void Update() => PlayerInputSource.SuppressGameplayInput = IsTyping || InventoryOverlay.IsOpen || MailOverlay.IsOpen;

    private void OnDestroy()
    {
        PlayerInputSource.SuppressGameplayInput = false;
        if (font != null) Destroy(font);
    }

    private async FTask Send()
    {
        if (sending) return;
        var content = input.text.Trim();
        if (content.Length == 0) return;
        var session = NetworkManager.Instance.GateSession;
        if (session == null || session.IsDisposed || !PlayerSelfModel.Instance.IsInWorld) return;
        sending = true;
        try
        {
            using var response = await session.C2Chat_SendRequest(PlayerSelfModel.Instance.WorldSessionId, content);
            if (response.ErrorCode == 0 && response.Result == ResultCode.Success)
                input.text = "";
            else if (response.Result == ResultCode.RateLimited)
                TipManager.Instance.ShowTip("聊天太快了，请稍后发送");
            else
                TipManager.Instance.ShowTip("消息发送失败");
        }
        catch (System.Exception exception) { Log.Error(exception); }
        finally { sending = false; }
    }

    private static GameObject ImageBox(string name, Transform parent, Sprite sprite, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        return go;
    }

    private Text Label(string name, Transform parent, int size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        var label = go.GetComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.color = color;
        label.raycastTarget = false;
        return label;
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
