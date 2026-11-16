using Fantasy;
using Fantasy.Async;
using Fantasy.MongdbModel;

/// <summary>游戏系统投递个人邮件的单一入口；收件人由服务端账号确定。</summary>
public static class MailHelper
{
    public static MailRecord Create(string sender, string title, string content, long gold = 0,
        IReadOnlyList<MailItem>? items = null)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return new MailRecord
        {
            MailId = Random.Shared.NextInt64(1, long.MaxValue),
            Sender = sender, Title = title, Content = content, Gold = gold,
            SentAtUnixMs = now, ExpiresAtUnixMs = now + (long)TimeSpan.FromDays(30).TotalMilliseconds,
            Items = items?.Select(item => new MailItem { ItemId = item.ItemId, Count = item.Count }).ToList() ?? new()
        };
    }

    public static async FTask<bool> SendAsync(Scene scene, string accountUser, string sender,
        string title, string content, long gold = 0, IReadOnlyList<MailItem>? items = null)
    {
        if (string.IsNullOrWhiteSpace(accountUser) || string.IsNullOrWhiteSpace(sender)
            || sender.Length > 32 || string.IsNullOrWhiteSpace(title) || title.Length > 64
            || string.IsNullOrWhiteSpace(content) || content.Length > 2000 || gold < 0
            || items?.Count > 10) return false;
        var attachments = new List<MailItem>();
        if (items != null)
            foreach (var item in items)
            {
                var config = ServerGameConfig.Tables.TbItem.GetOrDefault(item.ItemId);
                if (config == null || item.Count <= 0 || (long)item.Count > (long)config.MaxStack * InventoryRules.Capacity)
                    return false;
                attachments.Add(new MailItem { ItemId = item.ItemId, Count = item.Count });
            }
        using (await scene.CoroutineLockComponent.Wait((int)LockType.PlayerData, accountUser.GetHashCode()))
        {
            var player = await OnlinePlayerSystem.LoadAsync(scene, accountUser);
            if (player == null) return false;
            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            player.Mails.RemoveAll(mail => mail.ExpiresAtUnixMs <= now);
            if (player.Mails.Count >= 100) return false;
            player.Mails.Add(Create(sender, title, content, gold, attachments));
            player.MovementVersion++;
            player.IsDirty = true;
            var saved = await OnlinePlayerSystem.SaveAsync(scene, player);
            if (saved && !player.IsConnected) OnlinePlayerSystem.Remove(scene.GetComponent<OnlineComponent>(), player);
            return saved;
        }
    }
}
