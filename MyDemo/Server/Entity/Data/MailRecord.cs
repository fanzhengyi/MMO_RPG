namespace Fantasy.MongdbModel;

/// <summary>角色持有的邮件快照；与角色一起存库，离线时仍可投递。</summary>
public sealed class MailRecord
{
    public long MailId;
    public string Sender = "";
    public string Title = "";
    public string Content = "";
    public long SentAtUnixMs;
    public long ExpiresAtUnixMs;
    public long Gold;
    public List<MailItem> Items = new();
    public bool IsRead;
    public bool Claimed;
}

public sealed class MailItem
{
    public int ItemId;
    public int Count;
}
