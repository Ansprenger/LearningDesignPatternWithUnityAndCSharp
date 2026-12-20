/// <summary>
/// 抽象（Abstraction）：角色。
/// 持有武器引用（这就是"桥"）——角色和武器两个维度通过【组合】连接，可以独立变化、自由组合。
/// </summary>
public abstract class Bridge_Character
{
    protected IWeapon _weapon;   // 桥：持有"实现"的引用

    public Bridge_Character(IWeapon weapon)
    {
        _weapon = weapon;
    }

    /// <summary>换武器：运行时随时换，不用创建新的角色类</summary>
    public void SetWeapon(IWeapon weapon)
    {
        _weapon = weapon;
    }

    public abstract void Fight();
}
