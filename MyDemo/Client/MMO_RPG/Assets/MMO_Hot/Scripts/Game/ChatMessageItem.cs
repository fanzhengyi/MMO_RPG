using UnityEngine;
using UnityEngine.UI;

/// <summary>可复用的聊天消息视图；绑定时只更新文字、颜色和高度。</summary>
public sealed class ChatMessageItem : MonoBehaviour
{
    private Text sender;
    private Text body;
    private RectTransform rect;

    private void Awake()
    {
        rect = (RectTransform)transform;
        sender = transform.Find("Sender").GetComponent<Text>();
        body = transform.Find("Body").GetComponent<Text>();
    }

    public void Bind(string nickName, string content, bool isSelf)
    {
        sender.text = isSelf ? $"{nickName}  ·  我" : nickName;
        sender.color = isSelf ? new Color(0.48f, 0.85f, 0.94f) : new Color(0.96f, 0.78f, 0.48f);
        body.text = content;
        var bodyHeight = Mathf.Max(20f, body.preferredHeight);
        body.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 31f + bodyHeight);
    }
}
