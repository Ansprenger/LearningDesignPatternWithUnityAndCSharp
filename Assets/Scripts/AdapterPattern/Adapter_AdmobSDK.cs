using UnityEngine;

/// <summary>
/// Adaptee（被适配者）：模拟"Admob SDK"。
/// 注意：方法名和穿山甲【完全不同】（InitializeSDK / PlayRewardAd / DisplayInterstitial），
/// 这就是"接口不兼容"，需要适配器来统一。
/// </summary>
public class Adapter_AdmobSDK
{
    public void InitializeSDK(string appId)
    {
        Debug.Log("[Admob] 初始化 appId=" + appId);
    }

    public void PlayRewardAd(string unitId)
    {
        Debug.Log("[Admob] 播放激励视频 unitId=" + unitId);
    }

    public void DisplayInterstitial(string unitId)
    {
        Debug.Log("[Admob] 显示插屏 unitId=" + unitId);
    }
}
