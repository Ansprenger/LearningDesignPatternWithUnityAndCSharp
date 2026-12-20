using UnityEngine;

/// <summary>
/// 抽象装饰器：实现 IPlayerDisplay 接口，并持有一个被装饰对象。
/// 默认把所有方法"委托"给被装饰对象，具体装饰器重写以添加职责。
/// </summary>
public abstract class Decorator_Decorator : IPlayerDisplay
{
    protected IPlayerDisplay player;

    public Decorator_Decorator(IPlayerDisplay player)
    {
        this.player = player;
    }

    // 默认：全部委托给被装饰对象
    public virtual void Display() => player.Display();
    public virtual void SetColor(Color color) => player.SetColor(color);
    public virtual void SetScale(Vector3 scale) => player.SetScale(scale);
}
