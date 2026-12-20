/// <summary>
/// Adapter（适配器）：把"Admob SDK"适配成 IAdService 接口。
/// 同样实现 IAdService，只是内部转调 Admob 的方法。
/// </summary>
public class Adapter_AdmobAdapter : IAdService
{
    private Adapter_AdmobSDK _sdk;

    public Adapter_AdmobAdapter()
    {
        _sdk = new Adapter_AdmobSDK();
    }

    public void Initialize(string appId)
    {
        _sdk.InitializeSDK(appId);           // 转调 Admob 的 InitializeSDK
    }

    public void ShowRewardAd(string placementId)
    {
        _sdk.PlayRewardAd(placementId);      // 转调 Admob 的 PlayRewardAd
    }

    public void ShowInterstitial(string placementId)
    {
        _sdk.DisplayInterstitial(placementId); // 转调 Admob 的 DisplayInterstitial
    }
}
