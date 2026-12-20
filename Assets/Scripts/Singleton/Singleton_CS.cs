using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public abstract class Singleton_CS<T> where T: class, new()

{
    // 每个 T 对应一个独立的静态字段（C# 泛型按"具体类型"各自存储）
    // Lazy<T> 默认线程安全（ExecutionAndPublication）+ 延迟创建
    private static readonly Lazy<T> _instance = new Lazy<T>(() => new T());

    public static T Instance => _instance.Value;

    // 受保护的构造：只允许子类通过它创建
    protected Singleton_CS() { }
}

public class GameConfig : Singleton_CS<GameConfig>
{
    public string GameName { get; private set; }
    public int MaxLevel { get; private set; }

    // 构造函数 = 初始化（相当于 MonoBehaviour 单例里的 Awake）
    // 只在第一次访问 Instance 时执行一次
    public GameConfig()
    {
        GameName = "我的游戏";
        MaxLevel = 100;
        UnityEngine.Debug.Log("GameConfig 初始化完成（只执行一次）");
    }

    public void ShowInfo()
    {
        UnityEngine.Debug.Log($"游戏: {GameName}，满级: {MaxLevel}");
    }
}

