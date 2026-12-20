/// <summary>具体元素：武器。</summary>
public class Visitor_Weapon : Visitor_Equipment
{
    public int attack;
    public int price;

    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);   // 双重分派：把"自己"交给访问者
    }
}
