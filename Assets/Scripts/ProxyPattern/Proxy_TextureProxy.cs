using UnityEngine;

/// <summary>
/// 虚拟代理：延迟加载。
/// 创建代理对象很快（不加载纹理），第一次 Display 才真正创建"真实纹理"。
/// </summary>
public class Proxy_TextureProxy : IResource
{
    private Proxy_HeavyTexture _real;   // 真实对象（懒创建）
    private string _path;

    public Proxy_TextureProxy(string path)
    {
        _path = path;
        Debug.Log("【代理】创建了纹理代理: " + path + "（还没加载，很快）");
    }

    public void Display()
    {
        if (_real == null)                       // 第一次用到才真正加载
        {
            Debug.Log("【代理】第一次用到 " + _path + "，开始真正加载...");
            _real = new Proxy_HeavyTexture(_path);
        }
        _real.Display();
    }
}
