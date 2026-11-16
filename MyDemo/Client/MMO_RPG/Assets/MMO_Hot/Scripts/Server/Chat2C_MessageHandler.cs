using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Fantasy.Network.Interface;

/// <summary>只接收当前 Gate、当前世界会话的全服消息。</summary>
public sealed class Chat2C_MessageHandler : Message<Chat2C_Message>
{
    protected override async FTask Run(Session session, Chat2C_Message message)
    {
        if (NetworkManager.Instance.GateSession == session
            && PlayerSelfModel.Instance.IsInWorld
            && PlayerSelfModel.Instance.AcceptsWorld(message.WorldSessionId))
            ChatOverlay.Receive(message.NickName, message.Content, message.RoleId == PlayerSelfModel.Instance.RoleId);
        await FTask.CompletedTask;
    }
}
