using Fantasy;
using GameConfig;
using Newtonsoft.Json.Linq;

var checks = 0;
void Check(bool ok, string name)
{
    if (!ok) throw new Exception(name);
    Console.WriteLine("PASS " + name);
    checks++;
}

ServerGameConfig.Load();
var tables = ServerGameConfig.Tables;
Check(tables.TbItem.DataList.Count == 26, "26 sample items load through the server startup API");
var clientJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ClientData/tbitem.json"));
var serverJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ConfigData/tbitem.json"));
Check(clientJson == serverJson, "client and server exports are identical");
var client = new Tables(_ => JArray.Parse(clientJson));
Check(client.TbItem.Get(1001).Name == "小生命药瓶", "Chinese names and generated JSON reader");
Check(new[] {1001, 1002, 1003}.Select(id => client.TbItem[id].HpRestore).SequenceEqual(new[] {100, 300, 800}), "small/medium/large HP potions");
Check(new[] {1101, 1102, 1103}.Select(id => client.TbItem[id].MpRestore).SequenceEqual(new[] {100, 300, 800}), "small/medium/large MP potions");
Check(client.TbItem.GetOrDefault(-1) == null, "missing ID lookup");
var equipment = client.TbItem.DataList.Where(x => x.Type == ItemType.Equipment).ToArray();
Check(equipment.Length == 12 && equipment.All(x => !x.Stackable && x.MaxStack == 1 && x.UseType == ItemUseType.Equip && x.UseConsumeCount == 0), "equipment is unstackable and equipping does not consume it");
Check(equipment.Select(x => x.EquipSlot).Distinct().Count() == 6, "all six equipment categories");
Check(client.TbItem.DataList.Where(x => x.Type == ItemType.Consumable).All(x => x.MaxStack == 99 && x.EquipSlot == EquipSlot.None), "potion stacking and equipment separation");
Check(client.TbItem.DataList.All(x => x.Stackable ? x.MaxStack > 1 : x.MaxStack == 1), "stackable flag and single-slot limits agree");
Check(client.TbItem[4001].MaxStack == 1 && !client.TbItem[4001].Stackable && client.TbItem[4002].Stackable, "stackability is per item, not inferred from category");
Check(client.TbItem.DataList.Where(x => x.Type == ItemType.Quest).All(x => x.BindType == ItemBindType.OnAcquire && !x.Tradable && !x.Sellable && !x.Discardable), "quest items protected from accidental loss");
Check(client.TbItem.DataList.Where(x => x.Type == ItemType.Material).Count() == 4 && client.TbItem[3003].MaxStack == 999, "four crafting materials with large stacks");
Check(client.TbItem[5001].Type == ItemType.Container && client.TbItem[6001].Type == ItemType.Key && client.TbItem[5001].UseType == ItemUseType.None && client.TbItem[5001].UseParam == 0, "chest and key placeholders cannot grant unconfigured rewards");
Check(client.TbItem.DataList.Where(x => x.Type == ItemType.Consumable).All(x => x.UseType == ItemUseType.Restore && x.UseConsumeCount == 1), "potions expose successful-use consumption");

var temp = Path.Combine(Path.GetTempPath(), "mmo-config-test-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);
try
{
    void Reject(string name, string? json)
    {
        var path = Path.Combine(temp, "tbitem.json");
        if (json == null) File.Delete(path); else File.WriteAllText(path, json);
        var rejected = false;
        try { ServerGameConfig.Load(temp); }
        catch (Exception) { rejected = true; }
        Check(rejected && ReferenceEquals(tables, ServerGameConfig.Tables), name);
    }
    Reject("missing file fails without replacing good tables", null);
    Reject("malformed JSON fails without replacing good tables", "{broken");
    var duplicate = JArray.Parse(serverJson);
    duplicate.Add(duplicate[0].DeepClone());
    Reject("duplicate IDs fail without replacing good tables", duplicate.ToString());
}
finally { Directory.Delete(temp, true); }
Console.WriteLine($"Config checks: {checks}/{checks} passed");
