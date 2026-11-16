# 配置与导表

两端统一使用 **JSON + Luban 生成的 C# 类型**。当前物品表很小，JSON 方便排查问题；无需为服务端、客户端维护两份 Excel 或两套字段。

## 日常操作

1. 编辑 `Excel/Item.xlsx` 的 `Item` 页，从第 4 行开始增改物品，前三行保留。枚举列可以直接选中文下拉值。
2. 保存并关闭 Excel，双击本目录 `导出配置.bat`。也可在任意目录执行 `powershell -NoProfile -ExecutionPolicy Bypass -File <仓库路径>/Config/Export.ps1`。
3. 看到 `Export OK: ... items` 即成功。Luban 校验字段类型、枚举和唯一 ID；脚本另外检查堆叠、装备部位、非负数值和图标存在。校验失败时保留上次成功输出。
4. 服务端重新构建/重启；客户端等待 Unity 导入后运行。发布版本需要重新构建并发布 YooAsset 资源包。

首次使用需要安装 .NET 8 SDK。工具已包含在 `Tools/Luban`，导表不需要联网。

## Item 内容

现有 26 条开发示例：小/中/大生命药瓶、小/中/大法力药瓶，以及武器、首饰、腰带、靴子、头饰、衣物各两件；另有铁矿石、柔韧皮革、强化晶石、止血草、密封信件、遗失的徽章、冒险补给箱和古铜钥匙。首饰暂时共用一个装备部位，后续需要多个首饰槽时可再扩展。已绑定统一绘制的 20 张透明底图标，同部位两档装备共用图标，品质边框交给背包 UI 表现。数值用于开发验证，可在 Excel 调整。

字段包括 ID、名称、描述、类型、部位、品质、图标、堆叠上限、需求等级、出售价格、是否可交易、生命/法力恢复量、冷却毫秒、攻击、防御、生命/法力上限和排序。

配置只描述物品定义。背包实例应另外存 `ItemId`、数量、格子、装备唯一 ID、绑定和强化等数据。实际使用、出售、穿戴与扣除仍需后续背包业务在服务端校验。

### 背包字段

| 字段 | 用法 |
| --- | --- |
| `Stackable` | 是否允许堆叠；不依赖物品类型推断 |
| `MaxStack` | 单格上限；不可堆叠必须为 1，可堆叠必须大于 1 |
| `BindType` | 不绑定 / 获得绑定 / 使用绑定，实例另外记录 `IsBound` |
| `Tradable` | 配置允许交易；实际已绑定实例仍然不能交易 |
| `Sellable` | 是否可出售；与售价分开判断 |
| `Discardable` | 是否可丢弃 |
| `UseType` | 不可使用 / 恢复 / 穿戴 / 开启宝箱 |
| `UseConsumeCount` | 使用成功后的扣除数量；药瓶 1、装备 0 |
| `UseParam` | 预留的效果/掉落配置 ID，当前为 0 |

药瓶单格 99、材料单格 999、装备单格 1。任务信件不可堆叠，任务徽章可堆叠，说明堆叠能力由每条物品决定。任务物品默认获得绑定、禁止交易/出售/丢弃。

合并背包格子时，除了 `Stackable` 和 `MaxStack`，还要检查同 `ItemId`、同实际绑定状态；有强化、有效期或随机属性的实例也应匹配，独立装备实例不合并。建议实例字段为 `InstanceId / ItemId / Count / SlotIndex / IsBound`，按业务追加强化、耐久、有效期。

宝箱奖励表、钥匙关联、强化和任务交付尚未实现，因此宝箱当前 `UseType=不可使用`。接入奖励配置后再开放开启功能，不能将示例物品理解为已完成这些业务。

新图标位于 `Client/MMO_RPG/Assets/MMO_Hot/ArtRes/UISprites/Icon/Inventory`，原始图集和生成说明在 `Tools/Art/InventoryIcons`。

## 输出与读取

| 内容 | 路径 |
| --- | --- |
| 字段/枚举/表定义 | `Config/Defines/Item.xml` |
| Luban 入口配置 | `Config/luban.conf` |
| 共享生成 C# | `Client/MMO_RPG/Assets/MMO_Hot/Scripts/Config/Generated` |
| Unity JSON | `Client/MMO_RPG/Assets/MMO_Hot/Config/Luban` |
| 服务端 JSON | `Server/Entity/ConfigData` |

服务端 Entity 通过项目链接编译同一份生成 C#；Main 构建和 publish 会将 JSON 复制到程序旁的 `ConfigData`。启动时先调用 `ServerGameConfig.Load()`，失败则停止启动。

客户端 `GlobalManager` 在显示登录界面前调用 `ClientGameConfig.Load()`。使用现有 YooAsset 的 `Config` 收集目录，无需额外挂组件；JSON 解析后释放 TextAsset 句柄，生成的表保留在内存。当前同步读取适合初始化已下载完资源后的这份小表。

```csharp
// 客户端
var item = ClientGameConfig.Tables.TbItem.GetOrDefault(1001);
// 服务端 / Hotfix
var item = Fantasy.ServerGameConfig.Tables.TbItem.GetOrDefault(1001);
// item.Name / item.MaxStack / item.EquipSlot / item.HpRestore ...
// GetOrDefault 找不到返回 null；Get(id) 找不到会抛出异常。
```

改字段时同步改 XML 和 Excel 的前 3 行；新增表可沿用本配置，将表定义加入 Defines，生成的 Tables 会自动包含新表。

## 验证

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Config/Export.ps1
dotnet build Server/Server.sln
dotnet run --project Server/Tests/Config/Config.csproj
```

回归覆盖两端 JSON 一致、中文、六种药瓶、六类装备、堆叠开关与上限、任务物品保护、材料与宝箱预留行为、使用扣除数量、缺失 ID，以及缺文件/坏 JSON/重复 ID 时保留原配置。Unity 里应从 `Assets/Main/Init.unity` 启动完整流程。
