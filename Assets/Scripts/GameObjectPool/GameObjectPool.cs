using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 通用 GameObject 对象池：复用场景对象，避免频繁 Instantiate/Destroy。
/// 用法：
///     var pool = new GameObjectPool<Bullet>(bulletPrefab, prewarmCount: 20);
///     var bullet = pool.Get();   // 取出（自动激活）
///     pool.Release(bullet);      // 还回（自动失活）
/// </summary>
/// <typeparam name="T">要池化的组件类型，例如 Bullet、Enemy、Particle</typeparam>
public class GameObjectPool<T> where T : Component
{
    private readonly Queue<T> _idle = new Queue<T>();  // 空闲对象队列
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly int _maxIdle;                     // 池中最多保留的空闲数（0 = 无上限）

    private int _totalCount;                           // 累计创建的总数

    /// <summary>总共创建过多少对象</summary>
    public int CountAll => _totalCount;

    /// <summary>当前正在使用（激活）的对象数</summary>
    public int CountActive => _totalCount - _idle.Count;

    /// <summary>当前空闲（可复用）的对象数</summary>
    public int CountInactive => _idle.Count;

    public GameObjectPool(T prefab, int prewarmCount = 0, int maxIdle = 0, Transform parent = null)
    {
        _prefab = prefab;
        _parent = parent;
        _maxIdle = maxIdle;
        Prewarm(prewarmCount);
    }

    /// <summary>预热：预先创建 count 个对象放进池中</summary>
    public void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
            _idle.Enqueue(Create());
    }

    /// <summary>从池中取出一个对象（自动激活）</summary>
    public T Get()
    {
        T obj = _idle.Count > 0 ? _idle.Dequeue() : Create();
        obj.gameObject.SetActive(true);

        if (obj is IPoolable poolable)
            poolable.OnSpawned();   // 通知"被取出"，对象在这里做初始化/重置

        return obj;
    }

    /// <summary>把对象还回池中（自动失活）</summary>
    public void Release(T obj)
    {
        if (obj == null) return;

        if (obj is IPoolable poolable)
            poolable.OnDespawned(); // 先通知"被还回"，对象在这里重置状态

        obj.gameObject.SetActive(false);

        if (_maxIdle > 0 && _idle.Count >= _maxIdle)
        {
            Object.Destroy(obj.gameObject);  // 空闲数超上限，直接销毁
            _totalCount--;
        }
        else
        {
            _idle.Enqueue(obj);
        }
    }

    /// <summary>清空池（销毁所有空闲对象）</summary>
    public void Clear()
    {
        while (_idle.Count > 0)
        {
            var obj = _idle.Dequeue();
            if (obj != null)
            {
                Object.Destroy(obj.gameObject);
                _totalCount--;
            }
        }
    }

    private T Create()
    {
        T obj = Object.Instantiate(_prefab, _parent);
        obj.gameObject.SetActive(false);
        _totalCount++;
        return obj;
    }
}

/// <summary>
/// 实现此接口的对象，在取出/还回时会被对象池自动回调。
/// 用于重置状态，防止"脏对象"被复用时出现 bug。
/// </summary>
public interface IPoolable
{
    /// <summary>从池中取出时调用（做初始化/重置）</summary>
    void OnSpawned();

    /// <summary>还回池中时调用（做清理）</summary>
    void OnDespawned();
}
