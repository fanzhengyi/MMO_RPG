using GameConfig;
using Newtonsoft.Json.Linq;

namespace Fantasy;

/// <summary>服务启动前读取随构建部署的配置，Game/Hotfix 通过 Tables 查询。</summary>
public static class ServerGameConfig
{
    private static Tables? tables;
    public static Tables Tables => tables ?? throw new InvalidOperationException("游戏配置尚未加载。");

    public static void Load(string? directory = null)
    {
        directory ??= Path.Combine(AppContext.BaseDirectory, "ConfigData");
        var loaded = new Tables(name =>
        {
            var path = Path.Combine(directory, name + ".json");
            try
            {
                return JArray.Parse(File.ReadAllText(path));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"游戏配置加载失败：{path}。请执行 Config/导出配置.bat 并重新构建。", ex);
            }
        });
        tables = loaded;
    }
}
