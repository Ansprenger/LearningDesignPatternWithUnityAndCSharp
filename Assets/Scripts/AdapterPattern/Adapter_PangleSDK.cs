using UnityEngine;

/// <summary>
/// Adaptee（被适配者）：模拟"穿山甲 SDK"。
/// 第三方 SDK 的接口是固定的、不能改的，而且和我们的 IAdService 不兼容（方法名、参数都不一样）。
/// </summary>
public class Adapter_PangleSDK
{
    public void Init(string id)
    {
        Debug.Log("[穿山甲] 初始化 appId=" + id);
    }

    public void ShowReward(string posId)
    {
        Debug.Log("[穿山甲] 播放激励视频 posId=" + posId);
    }

    public void ShowInsert(string posId)
    {
        Debug.Log("[穿山甲] 播放插屏广告 posId=" + posId);
    }
}
