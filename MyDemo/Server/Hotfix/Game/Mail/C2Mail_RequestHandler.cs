using Fantasy;
using Fantasy.Async;
using Fantasy.MongdbModel;
using Fantasy.Network.Interface;

/// <summary>个人邮件由 Game 上的角色实体处理；不接受客户端伪造的收件人或附件。</summary>
public sealed class C2Mail_RequestHandler : AddressRPC<OnlineInfo, C2Mail_Request, Mail2C_Response>
{
    protected override async FTask Run(OnlineInfo player, C2Mail_Request request,
        Mail2C_Response response, Action reply)
    {
        response.Result = ResultCode.InvalidWorldSession;
        if (!player.IsInWorld || player.WorldSessionId != request.WorldSessionId) return;
        response.Result = ResultCode.InvalidMailOperation;
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var mail = request.Operation == 0 ? null : player.Mails.Find(item => item.MailId == request.MailId);
        switch (request.Operation)
        {
            case 0:
                response.Result = ResultCode.Success;
                break;
            case 1 when mail != null && mail.ExpiresAtUnixMs > now:
                if (!mail.IsRead) { mail.IsRead = true; MarkChanged(player); }
                response.Result = ResultCode.Success;
                break;
            case 2 when mail != null && mail.ExpiresAtUnixMs > now && !mail.Claimed:
                if (mail.Gold > long.MaxValue - player.Gold) break;
                if (!InventoryRules.TryAddMailItems(player, mail.Items))
                {
                    response.Result = ResultCode.MailboxFull;
                    break;
                }
                player.Gold += mail.Gold;
                mail.Claimed = mail.IsRead = true;
                MarkChanged(player);
                response.Result = ResultCode.Success;
                break;
            case 3 when mail != null && (mail.Claimed || (mail.Gold == 0 && mail.Items.Count == 0)
                                            || mail.ExpiresAtUnixMs <= now):
                player.Mails.Remove(mail);
                MarkChanged(player);
                response.Result = ResultCode.Success;
                break;
        }
        response.InventoryVersion = player.InventoryVersion;
        response.Gold = player.Gold;
        foreach (var item in player.Mails.Where(item => item.ExpiresAtUnixMs > now)
                     .OrderByDescending(item => item.SentAtUnixMs))
        {
            var info = new MailInfo
            {
                MailId = item.MailId, Sender = item.Sender, Title = item.Title,
                Content = item.Content, SentAtUnixMs = item.SentAtUnixMs,
                ExpiresAtUnixMs = item.ExpiresAtUnixMs, Gold = item.Gold,
                IsRead = item.IsRead, Claimed = item.Claimed
            };
            foreach (var attachment in item.Items)
                info.Items.Add(new MailAttachment { ItemId = attachment.ItemId, Count = attachment.Count });
            response.Mails.Add(info);
        }
        await FTask.CompletedTask;
    }

    private static void MarkChanged(OnlineInfo player)
    {
        player.MovementVersion++;
        player.IsDirty = true;
    }
}
