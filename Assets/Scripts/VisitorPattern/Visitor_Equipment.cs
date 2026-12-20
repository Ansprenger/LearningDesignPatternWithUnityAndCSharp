/// <summary>
/// 抽象元素（Element）：所有装备的基类。
/// 关键方法 Accept：接受一个访问者，内部调用 visitor.Visit(this)。
/// </summary>
public abstract class Visitor_Equipment
{
    public string name;
    public abstract void Accept(IVisitor visitor);
}
