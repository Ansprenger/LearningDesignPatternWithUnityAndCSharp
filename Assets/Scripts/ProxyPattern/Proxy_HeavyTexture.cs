using UnityEngine;

/// <summary>
/// 真实对象：加载一张大纹理（昂贵操作）。
/// 构造函数里就加载，所以"创建"这个对象本身就很慢。
/// </summary>
public class Proxy_HeavyTexture : IResource
{
    private string _path;

    public Proxy_HeavyTexture(string path)
    {
        _path = path;
        LoadFromDisk();   // 构造时就加载（模拟耗时操作）
    }

    private void LoadFromDisk()
    {
        Debug.Log("【真实纹理】正在加载大纹理: " + _path + " ...（模拟耗时 3 秒）");
        // 实际项目：这里从 Resources / AssetBundle 加载纹理，非常慢
    }

    public void Display()
    {
        Debug.Log("显示纹理: " + _path);
    }
}
