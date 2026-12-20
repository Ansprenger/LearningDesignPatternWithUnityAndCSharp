/// <summary>
/// 抽象访问者（Visitor）：为每种元素类型声明一个 Visit 方法。
/// 加"新操作" = 加一个新的访问者类，不改元素。
/// </summary>
public interface IVisitor
{
    void Visit(Visitor_Weapon weapon);
    void Visit(Visitor_Armor armor);
    void Visit(Visitor_Accessory accessory);
}
