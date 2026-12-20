/// <summary>
/// 实现接口（Implementor）：武器的统一接口。
/// 这是"维度一"，可以独立扩展（加新武器不用动角色类）。
/// </summary>
public interface IWeapon
{
    void Attack();
}
