using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton_Mono : MonoBehaviour
{
    private static Singleton_Mono _instance;
    private static bool _isQuitting;   // 退出标记，防止退出时重建"幽灵对象"

    public static Singleton_Mono Instance
    {
        get
        {
            if (_isQuitting)
                return null;            // 正在退出：直接返回 null，绝不创建

            if (_instance == null)
            {
                _instance = FindObjectOfType<Singleton_Mono>();

                if (_instance == null)
                {
                    var go = new GameObject(nameof(Singleton_Mono));
                    _instance = go.AddComponent<Singleton_Mono>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);   // 已有实例，销毁后来者
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始化逻辑放这里
    }

    private void OnDestroy()
    {
        // 判等：只有"被销毁的是单例本身"才清空，避免误清新实例
        if (_instance == this)
            _instance = null;
    }

    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    public void SingletonDebug()
    {
        Debug.Log("Singleton_Mono");
    }

}
