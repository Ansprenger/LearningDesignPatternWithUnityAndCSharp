/// <summary>
/// Adapter（适配器）：把"穿山甲 SDK"适配成 IAdService 接口。
/// 对象适配器：通过【组合】（持有 SDK 引用）实现 Target 接口。
/// </summary>
public class Adapter_PangleAdapter : IAdService
{
    private Adapter_PangleSDK _sdk;

    public Adapter_PangleAdapter()
    {
        _sdk = new Adapter_PangleSDK();
    }

    public void Initialize(string appId)
    {
        _sdk.Init(appId);                    // 转调穿山甲的 Init
    }

    public void ShowRewardAd(string placementId)
    {
        _sdk.ShowReward(placementId);        // 转调穿山甲的 ShowReward
    }

    public void ShowInterstitial(string placementId)
    {
        _sdk.ShowInsert(placementId);        // 转调穿山甲的 ShowInsert
    }
}
