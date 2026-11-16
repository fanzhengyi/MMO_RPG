using Fantasy;
using Fantasy.Async;
using Fantasy.MongdbModel;
using Fantasy.Network.Interface;

/// <summary>全服文字频道；身份来自 Gate 绑定的玩家实体，不接受客户端自报昵称和角色 ID。</summary>
public sealed class C2Chat_SendRequestHandler : AddressRPC<OnlineInfo, C2Chat_SendRequest, Chat2C_SendResponse>
{
    protected override async FTask Run(OnlineInfo sender, C2Chat_SendRequest request,
        Chat2C_SendResponse response, Action reply)
    {
        response.Result = ResultCode.InvalidWorldSession;
        if (!sender.IsInWorld || request.WorldSessionId != sender.WorldSessionId) return;

        var content = request.Content?.Trim();
        response.Result = ResultCode.InvalidChatMessage;
        if (string.IsNullOrEmpty(content) || content.Length > 120) return;
        foreach (var character in content)
            if (char.IsControl(character)) return;

        var now = Environment.TickCount64;
        response.Result = ResultCode.RateLimited;
        if (sender.LastChatAt != 0 && now - sender.LastChatAt < 1000) return;
        sender.LastChatAt = now;

        var sentAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        foreach (var receiver in sender.Scene.GetComponent<OnlineComponent>().PlayersByAccountUser.Values)
        {
            if (!receiver.IsInWorld) continue;
            sender.Scene.Send(receiver.GateSceneAddress, new Game2G_ChatMessage
            {
                GateSessionRuntimeId = receiver.GateSessionRuntimeId,
                WorldSessionId = receiver.WorldSessionId,
                RoleId = sender.Id,
                NickName = sender.NickName,
                Content = content,
                SentAtUnixMs = sentAt,
            });
        }
        response.Result = ResultCode.Success;
        await FTask.CompletedTask;
    }
}
