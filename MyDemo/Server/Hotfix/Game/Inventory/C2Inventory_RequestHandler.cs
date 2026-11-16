using Fantasy;
using Fantasy.Async;
using Fantasy.MongdbModel;
using Fantasy.Network.Interface;

/// <summary>玩家路由到本人 Game 实体；返回完整快照，避免客户端拼接多格变化。</summary>
public sealed class C2Inventory_RequestHandler : AddressRPC<OnlineInfo, C2Inventory_Request, Inventory2C_Response>
{
    protected override async FTask Run(OnlineInfo player, C2Inventory_Request request,
        Inventory2C_Response response, Action reply)
    {
        response.Result = ResultCode.InvalidWorldSession;
        if (!player.IsInWorld || player.WorldSessionId != request.WorldSessionId) return;
        response.Result = ResultCode.InvalidInventoryOperation;
        if (request.Operation == 0)
            response.Result = ResultCode.Success;
        else if (request.ExpectedVersion == player.InventoryVersion)
        {
            switch (request.Operation)
            {
                case 1:
                    if (InventoryRules.Move(player, request.FromSlot, request.ToSlot, request.ExpectedInstanceId))
                        response.Result = ResultCode.Success;
                    break;
                case 2:
                    InventoryRules.Sort(player);
                    response.Result = ResultCode.Success;
                    break;
            }
        }
        // 操作失败也带最新快照，客户端可立即校正过期格子。
        response.Capacity = InventoryRules.Capacity;
        response.Version = player.InventoryVersion;
        foreach (var item in player.Inventory)
            response.Entries.Add(new InventoryEntry
            {
                Slot = item.Slot, InstanceId = item.InstanceId, ItemId = item.ItemId, Count = item.Count
            });
        await FTask.CompletedTask;
    }
}
