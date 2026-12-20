using UnityEngine;

/// <summary>
/// 虚拟代理演示：
/// 一开始创建 5 个"纹理代理"（很快，不加载真实纹理），
/// 之后按 1~5 才真正加载对应纹理（懒加载），再按一次就直接显示（已缓存）。
/// </summary>
public class Proxy_Demo : MonoBehaviour
{
    private IResource[] _resources;
    private KeyCode[] _keys = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5 };

    void Start()
    {
        // 创建 5 个代理：只创建代理对象，不加载真实纹理（快）
        _resources = new IResource[]
        {
            new Proxy_TextureProxy("主角贴图.png"),
            new Proxy_TextureProxy("怪物贴图.png"),
            new Proxy_TextureProxy("场景贴图.png"),
            new Proxy_TextureProxy("UI贴图.png"),
            new Proxy_TextureProxy("特效贴图.png"),
        };

        Debug.Log("已创建 " + _resources.Length + " 个代理，但都还没真正加载纹理");
    }

    void Update()
    {
        for (int i = 0; i < _keys.Length; i++)
        {
            if (Input.GetKeyDown(_keys[i]))
            {
                _resources[i].Display();   // 第一次按才真正加载
            }
        }
    }
}
