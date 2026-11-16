# Luban 工具

当前随项目固定：`Luban 5.1.0+df34215d2e22035073d1af83d44e3ac0744dc3b3`，运行需要 .NET 8 runtime（安装 SDK 8 或更高版本且包含 .NET 8 runtime 即可）。

工具及模板来自 [官方示例项目](https://github.com/focus-creative-games/luban_examples/tree/main/Tools/Luban)，2026-11-11 获取。版本以本目录 `dotnet Luban.dll --version` 输出为准；无需每次导表下载工具。

JSON 生成目标：`cs-newtonsoft-json` + `json`。本目录保留 MIT 许可证；客户端 `Scripts/Config/Luban` 的 BeanBase / ITypeId 同样来自官方示例的 LubanLib。

升级时整套替换本目录（含 Templates），并重新导出、编译和运行配置回归，避免工具和模板版本混用。不要直接编辑生成代码。
