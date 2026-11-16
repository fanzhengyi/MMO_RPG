# 背包图标

使用内置 image_gen 生成，2026-11-11。两张原始透明图集保存在本目录；规则网格裁切并缩放到 256×256 的 20 张 PNG 位于 `Client/MMO_RPG/Assets/MMO_Hot/ArtRes/UISprites/Icon/Inventory`，已按单张 Sprite 导入，Item Excel 的 Icon 已绑定。

提示词方向：统一手绘中世纪奇幻 RPG 背包物品图标，透明底、无文字/边框、左上暖光、清晰轮廓，缩小后仍可辨认。完整提示词在 `prompts.json`。

- `atlas-4x4.png`：按行排列为小/中/大红药、小蓝药；中/大蓝药、剑、项链；腰带、靴子、头盔、护甲；铁矿、皮革、晶石、宝箱。
- `atlas-2x2.png`：草药、信件；任务徽章、钥匙。

同类两档装备当前共用美术，品质边框需由背包 UI 表现。源图集作为美术源文件保存在 Tools 下，不会被 YooAsset 重复打包。
