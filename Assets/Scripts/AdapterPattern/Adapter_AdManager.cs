using UnityEngine;

/// <summary>
/// Client（业务代码）：广告管理器。
/// 关键：只依赖 IAdService 接口，完全不关心底层是穿山甲还是 Admob。
/// 换 SDK = 在 Inspector 里切换 _sdkType（或改一行代码），业务代码零改动。
/// </summary>
public class Adapter_AdManager : MonoBehaviour
{
    [SerializeField] private AdSdkType _sdkType = AdSdkType.Admob;   // Inspector 里选 SDK

    private IAdService _adService;

    void Start()
    {
        // 根据选择的 SDK，创建对应的适配器
        _adService = CreateAdService(_sdkType);
        _adService.Initialize("my_app_id");
    }

    void Update()
    {
        // 业务代码只调接口方法，不知道底层是哪个 SDK
        if (Input.GetKeyDown(KeyCode.R)) _adService.ShowRewardAd("reward_pos_001");
        if (Input.GetKeyDown(KeyCode.I)) _adService.ShowInterstitial("insert_pos_001");
    }

    private IAdService CreateAdService(AdSdkType type)
    {
        switch (type)
        {
            case AdSdkType.Pangle: return new Adapter_PangleAdapter();
            case AdSdkType.Admob:  return new Adapter_AdmobAdapter();
            default: return null;
        }
    }
}

/// <summary>SDK 类型（决定用哪个适配器）</summary>
public enum AdSdkType
{
    Pangle,
    Admob
}
