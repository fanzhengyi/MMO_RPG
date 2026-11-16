using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas;
using Fantasy.MongdbModel;
using Fantasy.Network.Interface;

/// <summary>创建与进入共用角色锁，每个账号只允许一个角色。</summary>
public sealed class G2Game_CreateRoleHandler : AddressRPC<Scene, G2Game_CreateRoleRequest, Game2G_CreateRoleResponse>
{
    /// <summary>校验昵称并保存新角色，不绑定连接、不重复返回资料。</summary>
    protected override async FTask Run(Scene scene, G2Game_CreateRoleRequest request,
        Game2G_CreateRoleResponse response, Action reply)
    {
        response.Result = ResultCode.ServerError;
        if (string.IsNullOrEmpty(request.AccountUser)) return;
        // nickname：去掉首尾空白后的角色昵称。
        var nickname = request.NickName?.Trim();
        if (string.IsNullOrEmpty(nickname) || nickname.Length > 24)
        {
            response.Result = ResultCode.InvalidNickname;
            return;
        }
        using (await scene.CoroutineLockComponent.Wait((int)LockType.PlayerData, request.AccountUser.GetHashCode()))
        {
            if (await OnlinePlayerSystem.LoadAsync(scene, request.AccountUser) != null)
            {
                response.Result = ResultCode.RoleAlreadyExists;
                return;
            }
            // player：当前处理的服务端角色数据，包含持久资料和本次在线状态。
            var player = Entity.Create<OnlineInfo>(scene, false, true);
            player.AccountUser = request.AccountUser;
            player.NickName = nickname;
            player.Hp = player.MaxHp = 100;
            player.Mp = player.MaxMp = 100;
            player.Inventory.Add(new InventorySlotData { Slot = 0, InstanceId = Random.Shared.NextInt64(1, long.MaxValue), ItemId = 1001, Count = 20 });
            player.Inventory.Add(new InventorySlotData { Slot = 1, InstanceId = Random.Shared.NextInt64(1, long.MaxValue), ItemId = 1101, Count = 10 });
            player.Inventory.Add(new InventorySlotData { Slot = 2, InstanceId = Random.Shared.NextInt64(1, long.MaxValue), ItemId = 2001, Count = 1 });
            player.Mails.Add(MailHelper.Create("彼端信使", "欢迎来到彼端的世界",
                "旅者，欢迎抵达彼端。按 M 打开邮件，阅读来信；带附件的邮件可在此领取物品和金币。"));
            try { await scene.World.Database.Save(player); }
            catch { player.Dispose(); throw; }
            scene.GetComponent<OnlineComponent>().PlayersByAccountUser[player.AccountUser] = player;
            response.Result = ResultCode.Success;
        }
    }
}
