/// <summary>具体元素：饰品。</summary>
public class Visitor_Accessory : Visitor_Equipment
{
    public int attack;
    public int price;

    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}
