using Fantasy;
using Fantasy.MongdbModel;
using GameConfig;

/// <summary>背包规则只在 Game 执行，客户端不提交数量或物品类型。</summary>
public static class InventoryRules
{
    public const int Capacity = 80;

    /// <summary>先在副本上装入所有附件，全部容纳才一次提交。</summary>
    public static bool TryAddMailItems(OnlineInfo player, IReadOnlyList<MailItem> items)
    {
        var next = player.Inventory.Select(item => new InventorySlotData
        {
            Slot = item.Slot, InstanceId = item.InstanceId, ItemId = item.ItemId, Count = item.Count
        }).ToList();
        foreach (var attachment in items)
        {
            var config = ServerGameConfig.Tables.TbItem.GetOrDefault(attachment.ItemId);
            if (config == null || attachment.Count <= 0) return false;
            var remaining = attachment.Count;
            if (config.Stackable)
                foreach (var stack in next.Where(item => item.ItemId == attachment.ItemId))
                {
                    var moved = Math.Min(remaining, config.MaxStack - stack.Count);
                    stack.Count += moved;
                    remaining -= moved;
                    if (remaining == 0) break;
                }
            while (remaining > 0)
            {
                var occupied = next.Select(item => item.Slot).ToHashSet();
                var slot = Enumerable.Range(0, Capacity).FirstOrDefault(index => !occupied.Contains(index), -1);
                if (slot < 0) return false;
                var count = Math.Min(remaining, config.MaxStack);
                next.Add(new InventorySlotData
                {
                    Slot = slot, InstanceId = Random.Shared.NextInt64(1, long.MaxValue),
                    ItemId = attachment.ItemId, Count = count
                });
                remaining -= count;
            }
        }
        if (items.Count == 0) return true;
        player.Inventory = next;
        MarkChanged(player);
        return true;
    }

    public static bool Move(OnlineInfo player, int fromSlot, int toSlot, long expectedInstanceId)
    {
        if (fromSlot < 0 || fromSlot >= Capacity || toSlot < 0 || toSlot >= Capacity
            || fromSlot == toSlot) return false;
        var source = player.Inventory.Find(item => item.Slot == fromSlot);
        if (source == null || source.InstanceId != expectedInstanceId) return false;
        var target = player.Inventory.Find(item => item.Slot == toSlot);
        if (target != null && target.ItemId == source.ItemId)
        {
            var config = ServerGameConfig.Tables.TbItem.Get(source.ItemId);
            if (config.Stackable)
            {
                if (target.Count >= config.MaxStack) return false;
                var moved = Math.Min(source.Count, config.MaxStack - target.Count);
                target.Count += moved;
                source.Count -= moved;
                if (source.Count == 0) player.Inventory.Remove(source);
                MarkChanged(player);
                return true;
            }
        }
        source.Slot = toSlot;
        if (target != null) target.Slot = fromSlot;
        MarkChanged(player);
        return true;
    }

    public static void Sort(OnlineInfo player)
    {
        // 同一种物品先按原格顺序装满，再排装备、品质和配置排序号。
        var groups = player.Inventory.OrderBy(item => item.Slot).GroupBy(item => item.ItemId);
        var packed = new List<InventorySlotData>();
        foreach (var group in groups)
        {
            var config = ServerGameConfig.Tables.TbItem.Get(group.Key);
            if (config.Stackable)
            {
                var total = group.Sum(item => item.Count);
                foreach (var old in group)
                {
                    if (total == 0) break;
                    old.Count = Math.Min(total, config.MaxStack);
                    total -= old.Count;
                    packed.Add(old);
                }
            }
            else packed.AddRange(group);
        }
        var ordered = packed.OrderBy(item => ServerGameConfig.Tables.TbItem.Get(item.ItemId).Type == ItemType.Equipment ? 0 : 1)
            .ThenByDescending(item => (int)ServerGameConfig.Tables.TbItem.Get(item.ItemId).Quality)
            .ThenBy(item => ServerGameConfig.Tables.TbItem.Get(item.ItemId).SortOrder)
            .ThenBy(item => item.Slot).ToArray();
        for (var index = 0; index < ordered.Length; index++) ordered[index].Slot = index;
        player.Inventory = ordered.ToList();
        MarkChanged(player);
    }

    private static void MarkChanged(OnlineInfo player)
    {
        player.InventoryVersion++;
        // 现有定时存储使用 MovementVersion 检查写入期间是否又发生变化。
        player.MovementVersion++;
        player.IsDirty = true;
    }
}
