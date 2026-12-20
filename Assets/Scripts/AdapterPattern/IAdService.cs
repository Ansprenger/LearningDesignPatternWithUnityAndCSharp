/// <summary>
/// Target（目标接口）：游戏业务代码只依赖这个接口，不依赖任何具体 SDK。
/// 换 SDK 时，业务代码（调 IAdService 的地方）完全不用改。
/// </summary>
public interface IAdService
{
    void Initialize(string appId);
    void ShowRewardAd(string placementId);      // 激励视频
    void ShowInterstitial(string placementId);  // 插屏广告
}
