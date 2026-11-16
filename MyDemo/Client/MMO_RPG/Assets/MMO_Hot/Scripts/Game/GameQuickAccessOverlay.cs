using UnityEngine;
using UnityEngine.UI;

/// <summary>游戏界面的常驻入口；窗口自身只负责内容和开关状态。</summary>
public sealed class GameQuickAccessOverlay : MonoBehaviour
{
    private const string InventoryIcon = "Assets/MMO_Hot/ArtRes/UISprites/Icon/Inventory/chest.png";
    private const string MailIcon = "Assets/MMO_Hot/ArtRes/UISprites/Icon/Inventory/letter.png";
    private static GameQuickAccessOverlay current;
    private Font font;

    public static void Show()
    {
        if (current != null) return;
        var root = new GameObject("GameQuickAccess", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        current = root.AddComponent<GameQuickAccessOverlay>();
    }

    public static void Hide()
    {
        if (current == null) return;
        Destroy(current.gameObject);
        current = null;
    }

    private void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "Arial" }, 16);
        CreateButton("InventoryButton", "背包 B", InventoryIcon, -128, InventoryOverlay.Toggle);
        CreateButton("MailButton", "邮件 M", MailIcon, -24, MailOverlay.Toggle);
    }

    private void CreateButton(string name, string caption, string iconPath, float x, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(transform, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(x, -20);
        rect.sizeDelta = new Vector2(92, 92);
        var background = go.GetComponent<Image>();
        background.color = new Color(.025f, .07f, .12f, .94f);
        var border = go.AddComponent<Outline>();
        border.effectColor = new Color(.75f, .55f, .25f, .95f);
        border.effectDistance = new Vector2(2, -2);
        var button = go.GetComponent<Button>();
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, .86f, .64f);
        colors.pressedColor = new Color(.7f, .64f, .52f);
        button.colors = colors;
        button.onClick.AddListener(onClick);

        var icon = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        icon.transform.SetParent(rect, false);
        var iconRect = (RectTransform)icon.transform;
        iconRect.anchorMin = iconRect.anchorMax = iconRect.pivot = new Vector2(.5f, .5f);
        iconRect.anchoredPosition = new Vector2(0, 10);
        iconRect.sizeDelta = new Vector2(58, 58);
        var iconImage = icon.GetComponent<Image>();
        iconImage.sprite = ResManager.Instance.Load<Sprite>(iconPath);
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;

        var textObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(rect, false);
        var labelRect = (RectTransform)textObject.transform;
        labelRect.anchorMin = new Vector2(0, 0);
        labelRect.anchorMax = new Vector2(1, 0);
        labelRect.pivot = new Vector2(.5f, 0);
        labelRect.anchoredPosition = new Vector2(0, 5);
        labelRect.sizeDelta = new Vector2(0, 21);
        var label = textObject.GetComponent<Text>();
        label.font = font;
        label.fontSize = 15;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(1f, .85f, .58f);
        label.text = caption;
        label.raycastTarget = false;
    }

    private void OnDestroy()
    {
        if (font != null) Destroy(font);
    }
}
