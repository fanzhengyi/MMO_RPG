using Fantasy;
using Fantasy.Async;
using Fantasy.Network.Interface;

/// <summary>只向当前世界会话推送 Game 确认的聊天消息。</summary>
public sealed class Game2G_ChatMessageHandler : Address<Scene, Game2G_ChatMessage>
{
    protected override async FTask Run(Scene scene, Game2G_ChatMessage message)
    {
        if (!GateSessionHelper.TryGetWorldSession(scene, message.GateSessionRuntimeId,
            message.WorldSessionId, out var session)) return;
        session.Send(new Chat2C_Message
        {
            RoleId = message.RoleId,
            NickName = message.NickName,
            Content = message.Content,
            SentAtUnixMs = message.SentAtUnixMs,
            WorldSessionId = message.WorldSessionId,
        });
        await FTask.CompletedTask;
    }
}
