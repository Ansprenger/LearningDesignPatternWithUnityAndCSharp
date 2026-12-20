using UnityEngine;

/// <summary>
/// 抽象组件接口。
/// 装饰器和具体组件都实现它，因此可以"透明"地互相替换、自由嵌套。
/// 注意：SetColor / SetScale 放进接口，是为了让装饰器能通过接口"添加职责"（换装/改称号），
/// 而不必依赖具体的 Decorator_Player 类型。
/// </summary>
public interface IPlayerDisplay
{
    void Display();
    void SetColor(Color color);
    void SetScale(Vector3 scale);
}
