using UnityEngine;

/// <summary>具体装饰器：称号（改变大小）。透明装饰。</summary>
public class Decorator_Title : Decorator_Decorator
{
    private Vector3 titleScale;

    public Decorator_Title(IPlayerDisplay player, Vector3 scale) : base(player)
    {
        titleScale = scale;
    }

    public override void Display()
    {
        SetScale(titleScale);    // ① 添加职责：改称号（大小）
        player.Display();        // ② 调用被装饰对象
    }
}
