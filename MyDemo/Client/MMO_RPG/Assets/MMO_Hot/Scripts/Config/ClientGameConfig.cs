using System;
using GameConfig;
using Newtonsoft.Json.Linq;
using UnityEngine;

/// <summary>YooAsset 初始化后、登录界面显示前加载；物品配置常驻内存。</summary>
public static class ClientGameConfig
{
    private static Tables tables;
    public static Tables Tables => tables ?? throw new InvalidOperationException("游戏配置尚未加载。");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() => tables = null;

    public static void Load()
    {
        var loaded = new Tables(name =>
        {
            var location = $"Assets/MMO_Hot/Config/Luban/{name}.json";
            try
            {
                return JArray.Parse(ResManager.Instance.Load<TextAsset>(location).text);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"游戏配置加载失败：{location}。请先导表并更新资源包。", ex);
            }
            finally
            {
                ResManager.Instance.Unload<TextAsset>(location);
            }
        });
        // 全部读取成功才发布，避免失败时暴露半份配置。
        tables = loaded;
    }
}
