using UnityEngine;

/// <summary>
/// 具体装饰器：时装（改变颜色）。
/// 透明装饰：只实现接口方法，不额外添加公开方法，因此可以无限嵌套。
/// </summary>
public class Decorator_Fashion : Decorator_Decorator
{
    private Color fashionColor;

    public Decorator_Fashion(IPlayerDisplay player, Color color) : base(player)
    {
        fashionColor = color;
    }

    public override void Display()
    {
        SetColor(fashionColor);   // ① 添加职责：换装
        player.Display();         // ② 调用被装饰对象
    }
}
