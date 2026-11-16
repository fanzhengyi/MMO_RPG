namespace Fantasy.MongdbModel;

/// <summary>背包中一组实际物品。Slot 是位置，InstanceId 用于拒绝过期拖拽。</summary>
public sealed class InventorySlotData
{
    public int Slot;
    public long InstanceId;
    public int ItemId;
    public int Count;
}
